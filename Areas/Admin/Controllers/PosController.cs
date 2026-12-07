using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoAn.Models;
using DoAn.Services;

namespace DoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Staff")]
    public class PosController : Controller
    {
        private readonly DataContext _context;
        private readonly PromotionService _promo;

        public PosController(DataContext context, PromotionService promo)
        {
            _context = context;
            _promo = promo;
        }

        // GET: Admin/Pos
        public async Task<IActionResult> Index()
        {
            var sales = await _promo.GetActiveSalesAsync();
            var products = await _context.Products
                .Include(p => p.Category)
                .OrderBy(p => p.ProductName)
                .ToListAsync();

            ViewBag.Categories = await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync();
            ViewBag.Customers = await _context.Users
                .Include(u => u.Role)
                .Where(u => u.IsActive && u.Role != null && u.Role.RoleName == "Customer")
                .OrderBy(u => u.FullName)
                .ToListAsync();
            ViewBag.ActiveSales = sales;

            return View(products);
        }

        public class PosCartItemReq
        {
            public int ProductID { get; set; }
            public int Quantity { get; set; }
        }

        public class PosCheckoutReq
        {
            public int? CustomerId { get; set; }
            public string? CustomerName { get; set; }
            public string? CustomerPhone { get; set; }
            public string PaymentMethod { get; set; } = "Tiền mặt tại quầy";
            public decimal CashReceived { get; set; }
            public string? Note { get; set; }
            public List<PosCartItemReq> Items { get; set; } = new();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout([FromBody] PosCheckoutReq req)
        {
            if (req == null || req.Items == null || !req.Items.Any())
                return BadRequest(new { message = "Giỏ hàng tại quầy đang trống." });

            var productIds = req.Items.Select(i => i.ProductID).Distinct().ToList();
            var dbProducts = await _context.Products
                .Where(p => productIds.Contains(p.ProductID))
                .ToDictionaryAsync(p => p.ProductID);

            var sales = await _promo.GetActiveSalesAsync();

            using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                decimal subtotal = 0;
                var orderItems = new List<OrderItem>();

                foreach (var reqItem in req.Items)
                {
                    if (reqItem.Quantity <= 0) continue;
                    if (!dbProducts.TryGetValue(reqItem.ProductID, out var prod))
                        return BadRequest(new { message = $"Sản phẩm #{reqItem.ProductID} không tồn tại." });

                    if (prod.StockQuantity < reqItem.Quantity)
                        return BadRequest(new { message = $"[{prod.ProductName}] chỉ còn {prod.StockQuantity} {prod.Unit} trong kho." });

                    decimal unitPrice = sales.TryGetValue(prod.ProductID, out var sale) && sale.SalePrice < prod.Price
                        ? sale.SalePrice
                        : prod.Price;

                    decimal lineTotal = unitPrice * reqItem.Quantity;
                    subtotal += lineTotal;

                    prod.StockQuantity -= reqItem.Quantity;

                    orderItems.Add(new OrderItem
                    {
                        ProductID = prod.ProductID,
                        ProductName = prod.ProductName,
                        Quantity = reqItem.Quantity,
                        UnitPrice = unitPrice,
                        LineTotal = lineTotal
                    });
                }

                if (!orderItems.Any())
                    return BadRequest(new { message = "Chưa có sản phẩm hợp lệ để thanh toán." });

                string receiverName = "Khách lẻ tại quầy";
                string receiverPhone = "Tại quầy";
                int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int staffId);
                int userId = staffId > 0 ? staffId : (await _context.Users.Select(u => u.UserID).FirstOrDefaultAsync());

                if (req.CustomerId.HasValue && req.CustomerId.Value > 0)
                {
                    var cust = await _context.Users.FindAsync(req.CustomerId.Value);
                    if (cust != null)
                    {
                        userId = cust.UserID;
                        receiverName = cust.FullName;
                        receiverPhone = cust.Phone ?? "Tại quầy";
                    }
                }
                else if (!string.IsNullOrWhiteSpace(req.CustomerName))
                {
                    receiverName = req.CustomerName.Trim();
                    receiverPhone = string.IsNullOrWhiteSpace(req.CustomerPhone) ? "Tại quầy" : req.CustomerPhone.Trim();
                }

                var code = $"POS{DateTime.Now:yyMMddHHmmss}";
                var order = new Order
                {
                    OrderCode = code,
                    UserID = userId,
                    ReceiverName = receiverName,
                    ReceiverPhone = receiverPhone,
                    AddressDetail = "Mua trực tiếp tại quầy",
                    PaymentMethod = req.PaymentMethod,
                    Note = req.Note,
                    Subtotal = subtotal,
                    ShippingFee = 0,
                    TotalAmount = subtotal,
                    Status = "Hoàn thành",
                    OrderDate = DateTime.Now,
                    OrderItems = orderItems
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                await tx.CommitAsync();

                return Ok(new
                {
                    ok = true,
                    orderId = order.OrderID,
                    orderCode = order.OrderCode,
                    totalAmount = order.TotalAmount,
                    change = req.CashReceived > order.TotalAmount ? req.CashReceived - order.TotalAmount : 0
                });
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return StatusCode(500, new { message = "Lỗi khi lưu hóa đơn: " + ex.Message });
            }
        }

        // GET: Admin/Pos/Receipt/5
        public async Task<IActionResult> Receipt(int id, decimal? cash)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.OrderID == id);
            if (order == null) return NotFound();

            ViewBag.CashReceived = cash ?? order.TotalAmount;
            return View(order);
        }
    }
}
