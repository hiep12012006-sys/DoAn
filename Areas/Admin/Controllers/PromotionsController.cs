using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoAn.Models;

namespace DoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Staff")]
    public class PromotionsController : Controller
    {
        private readonly DataContext _context;

        public PromotionsController(DataContext context)
        {
            _context = context;
        }

        // GET: Admin/Promotions
        public async Task<IActionResult> Index(string? status)
        {
            var query = _context.Promotions
                .Include(p => p.PromotionProducts)
                    .ThenInclude(pp => pp.Product)
                .AsQueryable();

            var now = DateTime.Now;
            if (status == "active")
            {
                query = query.Where(p => p.IsActive && p.StartAt <= now && p.EndAt >= now);
            }
            else if (status == "upcoming")
            {
                query = query.Where(p => p.IsActive && p.StartAt > now);
            }
            else if (status == "expired")
            {
                query = query.Where(p => p.EndAt < now);
            }
            else if (status == "off")
            {
                query = query.Where(p => !p.IsActive);
            }

            ViewBag.CurrentStatus = status;
            var list = await query.OrderByDescending(p => p.StartAt).ToListAsync();
            return View(list);
        }

        // GET: Admin/Promotions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var promo = await _context.Promotions
                .Include(p => p.PromotionProducts)
                    .ThenInclude(pp => pp.Product)
                .FirstOrDefaultAsync(m => m.PromotionID == id);

            if (promo == null) return NotFound();

            return View(promo);
        }

        private async Task LoadCatalogAsync()
        {
            ViewBag.Products = await _context.Products
                .OrderBy(p => p.ProductName)
                .Select(p => new
                {
                    p.ProductID,
                    p.ProductName,
                    p.Price,
                    p.CategoryID
                })
                .ToListAsync();

            ViewBag.Categories = await _context.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.CategoryID)
                .Select(c => new
                {
                    c.CategoryID,
                    c.CategoryName
                })
                .ToListAsync();
        }

        private static IEnumerable<PromoProductDto> DistinctValidProducts(IEnumerable<PromoProductDto>? items)
        {
            if (items == null) return Enumerable.Empty<PromoProductDto>();
            return items
                .Where(i => i.ProductId > 0 && i.SalePrice > 0)
                .GroupBy(i => i.ProductId)
                .Select(g => g.Last());
        }

        // GET: Admin/Promotions/Create
        public async Task<IActionResult> Create()
        {
            await LoadCatalogAsync();

            return View(new Promotion
            {
                StartAt = DateTime.Now,
                EndAt = DateTime.Now.AddDays(7)
            });
        }

        // POST: Admin/Promotions/CreatePromo
        [HttpPost]
        public async Task<IActionResult> CreatePromo([FromBody] SavePromoRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.PromotionName))
            {
                return Json(new { success = false, message = "Vui lòng nhập tên chương trình khuyến mãi!" });
            }

            if (request.StartAt >= request.EndAt)
            {
                return Json(new { success = false, message = "Thời gian kết thúc phải lớn hơn thời gian bắt đầu!" });
            }

            var promo = new Promotion
            {
                PromotionName = request.PromotionName.Trim(),
                Description = request.Description?.Trim(),
                StartAt = request.StartAt,
                EndAt = request.EndAt,
                IsActive = request.IsActive
            };

            foreach (var item in DistinctValidProducts(request.Products))
            {
                promo.PromotionProducts.Add(new PromotionProduct
                {
                    ProductID = item.ProductId,
                    SalePrice = item.SalePrice
                });
            }

            _context.Promotions.Add(promo);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Tạo chương trình khuyến mãi [{promo.PromotionName}] thành công!";
            return Json(new { success = true, promoId = promo.PromotionID, redirectUrl = "/Admin/Promotions" });
        }

        // GET: Admin/Promotions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var promo = await _context.Promotions
                .Include(p => p.PromotionProducts)
                    .ThenInclude(pp => pp.Product)
                .FirstOrDefaultAsync(m => m.PromotionID == id);

            if (promo == null) return NotFound();

            await LoadCatalogAsync();

            return View(promo);
        }

        // POST: Admin/Promotions/UpdatePromo
        [HttpPost]
        public async Task<IActionResult> UpdatePromo([FromBody] SavePromoRequest request)
        {
            if (request == null || request.PromotionId <= 0 || string.IsNullOrWhiteSpace(request.PromotionName))
            {
                return Json(new { success = false, message = "Dữ liệu khuyến mãi không hợp lệ!" });
            }

            if (request.StartAt >= request.EndAt)
            {
                return Json(new { success = false, message = "Thời gian kết thúc phải lớn hơn thời gian bắt đầu!" });
            }

            var promo = await _context.Promotions
                .Include(p => p.PromotionProducts)
                .FirstOrDefaultAsync(p => p.PromotionID == request.PromotionId);

            if (promo == null)
            {
                return Json(new { success = false, message = "Không tìm thấy chương trình khuyến mãi!" });
            }

            promo.PromotionName = request.PromotionName.Trim();
            promo.Description = request.Description?.Trim();
            promo.StartAt = request.StartAt;
            promo.EndAt = request.EndAt;
            promo.IsActive = request.IsActive;

            // Xóa các sản phẩm cũ và thêm lại danh sách mới
            _context.PromotionProducts.RemoveRange(promo.PromotionProducts);

            foreach (var item in DistinctValidProducts(request.Products))
            {
                promo.PromotionProducts.Add(new PromotionProduct
                {
                    PromotionID = promo.PromotionID,
                    ProductID = item.ProductId,
                    SalePrice = item.SalePrice
                });
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = $"Cập nhật chương trình khuyến mãi [{promo.PromotionName}] thành công!";
            return Json(new { success = true, redirectUrl = "/Admin/Promotions" });
        }

        // POST: Admin/Promotions/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var promo = await _context.Promotions
                .Include(p => p.PromotionProducts)
                .FirstOrDefaultAsync(p => p.PromotionID == id);

            if (promo != null)
            {
                if (promo.PromotionProducts != null && promo.PromotionProducts.Any())
                {
                    _context.PromotionProducts.RemoveRange(promo.PromotionProducts);
                }

                _context.Promotions.Remove(promo);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã xóa chương trình khuyến mãi [{promo.PromotionName}] thành công!";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/Promotions/ToggleStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var promo = await _context.Promotions.FindAsync(id);
            if (promo != null)
            {
                promo.IsActive = !promo.IsActive;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã {(promo.IsActive ? "BẬT" : "TẮT")} chương trình khuyến mãi [{promo.PromotionName}]!";
            }
            return RedirectToAction(nameof(Index));
        }
    }

    public class SavePromoRequest
    {
        public int PromotionId { get; set; }
        public string PromotionName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public bool IsActive { get; set; } = true;
        public List<PromoProductDto> Products { get; set; } = new List<PromoProductDto>();
    }

    public class PromoProductDto
    {
        public int ProductId { get; set; }
        public decimal SalePrice { get; set; }
    }
}
