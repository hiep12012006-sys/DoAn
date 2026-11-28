using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DoAn.Models;

namespace DoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Staff")]
    public class PurchaseReceiptsController : Controller
    {
        private readonly DataContext _context;

        public PurchaseReceiptsController(DataContext context)
        {
            _context = context;
        }

        // GET: Admin/PurchaseReceipts
        public async Task<IActionResult> Index(int? supplierId, DateTime? fromDate, DateTime? toDate)
        {
            var query = _context.PurchaseReceipts
                .Include(p => p.Supplier)
                .Include(p => p.User)
                .Include(p => p.PurchaseReceiptDetails)
                    .ThenInclude(d => d.Product)
                .AsQueryable();

            if (supplierId.HasValue && supplierId.Value > 0)
            {
                query = query.Where(p => p.SupplierID == supplierId.Value);
            }

            if (fromDate.HasValue)
            {
                query = query.Where(p => p.ReceiptDate >= fromDate.Value.Date);
            }

            if (toDate.HasValue)
            {
                var endDay = toDate.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(p => p.ReceiptDate <= endDay);
            }

            var list = await query.OrderByDescending(p => p.ReceiptDate).ToListAsync();

            ViewBag.Suppliers = await _context.Suppliers.OrderBy(s => s.SupplierName).ToListAsync();
            ViewBag.CurrentSupplierId = supplierId;
            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");

            // KPI thống kê
            ViewBag.TotalImportAmount = list.Sum(p => p.TotalAmount);
            ViewBag.TotalReceiptCount = list.Count;
            ViewBag.TotalProductQty = list.Sum(p => p.PurchaseReceiptDetails?.Sum(d => d.Quantity) ?? 0);

            return View(list);
        }

        // GET: Admin/PurchaseReceipts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var receipt = await _context.PurchaseReceipts
                .Include(p => p.Supplier)
                .Include(p => p.User)
                .Include(p => p.PurchaseReceiptDetails)
                    .ThenInclude(d => d.Product)
                .FirstOrDefaultAsync(m => m.PurchaseReceiptID == id);

            if (receipt == null) return NotFound();

            return View(receipt);
        }

        // GET: Admin/PurchaseReceipts/Print/5
        public async Task<IActionResult> Print(int? id)
        {
            if (id == null) return NotFound();

            var receipt = await _context.PurchaseReceipts
                .Include(p => p.Supplier)
                .Include(p => p.User)
                .Include(p => p.PurchaseReceiptDetails)
                    .ThenInclude(d => d.Product)
                .FirstOrDefaultAsync(m => m.PurchaseReceiptID == id);

            if (receipt == null) return NotFound();

            return View(receipt);
        }

        // GET: Admin/PurchaseReceipts/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.SupplierID = new SelectList(await _context.Suppliers.OrderBy(s => s.SupplierName).ToListAsync(), "SupplierID", "SupplierName");
            ViewBag.Products = await _context.Products
                .OrderBy(p => p.ProductName)
                .Select(p => new {
                    p.ProductID,
                    p.ProductName,
                    p.Price,
                    p.StockQuantity,
                    p.Unit
                })
                .ToListAsync();

            return View();
        }

        // POST: Admin/PurchaseReceipts/CreateReceipt
        [HttpPost]
        public async Task<IActionResult> CreateReceipt([FromBody] CreateReceiptRequest request)
        {
            if (request == null || request.Items == null || !request.Items.Any())
            {
                return Json(new { success = false, message = "Vui lòng chọn ít nhất một sản phẩm cần nhập kho!" });
            }

            if (request.SupplierId <= 0)
            {
                return Json(new { success = false, message = "Vui lòng chọn nhà cung cấp hàng hóa!" });
            }

            var supplier = await _context.Suppliers.FindAsync(request.SupplierId);
            if (supplier == null)
            {
                return Json(new { success = false, message = "Không tìm thấy nhà cung cấp đã chọn!" });
            }

            // Lấy UserID người lập phiếu
            int currentUserId = 1; // Mặc định Quản trị viên
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userIdClaim, out int uid) && uid > 0)
            {
                currentUserId = uid;
            }

            decimal totalAmount = 0;
            var details = new List<PurchaseReceiptDetail>();

            foreach (var item in request.Items)
            {
                if (item.Quantity <= 0 || item.ImportPrice < 0)
                {
                    continue;
                }

                var product = await _context.Products.FindAsync(item.ProductId);
                if (product == null) continue;

                decimal lineTotal = item.Quantity * item.ImportPrice;
                totalAmount += lineTotal;

                details.Add(new PurchaseReceiptDetail
                {
                    ProductID = item.ProductId,
                    Quantity = item.Quantity,
                    ImportPrice = item.ImportPrice,
                    LineTotal = lineTotal
                });

                // TỰ ĐỘNG TĂNG SỐ LƯỢNG TỒN KHO CỦA SẢN PHẨM KHI NHẬP HÀNG
                product.StockQuantity += item.Quantity;
            }

            if (!details.Any())
            {
                return Json(new { success = false, message = "Không có sản phẩm nào hợp lệ để nhập kho!" });
            }

            var receipt = new PurchaseReceipt
            {
                SupplierID = request.SupplierId,
                UserID = currentUserId,
                ReceiptDate = request.ReceiptDate ?? DateTime.Now,
                TotalAmount = totalAmount,
                PurchaseReceiptDetails = details
            };

            _context.PurchaseReceipts.Add(receipt);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Đã tạo phiếu nhập kho #PN{receipt.PurchaseReceiptID:D5} thành công! Tồn kho đã được cộng thêm.";
            return Json(new { success = true, receiptId = receipt.PurchaseReceiptID, redirectUrl = $"/Admin/PurchaseReceipts/Details/{receipt.PurchaseReceiptID}" });
        }

        // POST: Admin/PurchaseReceipts/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var receipt = await _context.PurchaseReceipts
                .Include(p => p.PurchaseReceiptDetails)
                .FirstOrDefaultAsync(p => p.PurchaseReceiptID == id);

            if (receipt != null)
            {
                // Khi xóa phiếu nhập, trừ lại tồn kho đã cộng
                if (receipt.PurchaseReceiptDetails != null)
                {
                    foreach (var d in receipt.PurchaseReceiptDetails)
                    {
                        var prod = await _context.Products.FindAsync(d.ProductID);
                        if (prod != null)
                        {
                            prod.StockQuantity = Math.Max(0, prod.StockQuantity - d.Quantity);
                        }
                    }
                    _context.PurchaseReceiptDetails.RemoveRange(receipt.PurchaseReceiptDetails);
                }

                _context.PurchaseReceipts.Remove(receipt);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã xóa phiếu nhập kho #PN{receipt.PurchaseReceiptID:D5} thành công và hoàn trả số lượng tồn kho.";
            }

            return RedirectToAction(nameof(Index));
        }
    }

    public class CreateReceiptRequest
    {
        public int SupplierId { get; set; }
        public DateTime? ReceiptDate { get; set; }
        public List<ReceiptItemDto> Items { get; set; } = new List<ReceiptItemDto>();
    }

    public class ReceiptItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal ImportPrice { get; set; }
    }
}
