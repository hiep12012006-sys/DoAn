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

namespace DoAn.Controllers
{
    /// <summary>
    /// API đồng bộ giỏ hàng giữa trình duyệt (localStorage) và CSDL (Carts / CartItems).
    /// </summary>
    [Authorize]
    [Route("api/cart")]
    public class CartSyncController : Controller
    {
        private readonly DataContext _context;
        private readonly PromotionService _promo;

        public CartSyncController(DataContext context, PromotionService promo)
        {
            _context = context;
            _promo = promo;
        }

        private int GetUserId()
        {
            var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(claim, out int id) ? id : 0;
        }

        private async Task<Cart> GetOrCreateCartAsync(int userId)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserID == userId);

            if (cart == null)
            {
                cart = new Cart { UserID = userId, UpdatedAt = DateTime.Now };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }
            return cart;
        }

        /// <summary>Trả về giỏ hàng trên server, kèm giá thực tế (đã áp giá Sale).</summary>
        private async Task<List<object>> BuildCartDtoAsync(Cart cart)
        {
            var productIds = cart.CartItems.Select(i => i.ProductID).ToList();
            var products = await _context.Products
                .Where(p => productIds.Contains(p.ProductID))
                .ToDictionaryAsync(p => p.ProductID);

            var result = new List<object>();
            foreach (var item in cart.CartItems)
            {
                if (!products.TryGetValue(item.ProductID, out var p)) continue;
                result.Add(new
                {
                    id = p.ProductID,
                    name = p.ProductName,
                    price = await _promo.GetEffectivePriceAsync(p),
                    image = p.ImageURL ?? "",
                    unit = p.Unit ?? "Gói",
                    qty = item.Quantity
                });
            }
            return result;
        }

        // GET: /api/cart  -> lấy giỏ hàng đã lưu trên server
        [HttpGet("")]
        public async Task<IActionResult> Get()
        {
            int userId = GetUserId();
            if (userId <= 0) return Json(new { success = false });

            var cart = await GetOrCreateCartAsync(userId);
            return Json(new { success = true, items = await BuildCartDtoAsync(cart) });
        }

        // POST: /api/cart/merge  -> gộp giỏ trên máy vào giỏ server (dùng khi vừa đăng nhập)
        [HttpPost("merge")]
        public async Task<IActionResult> Merge([FromBody] List<CartSyncItem> localItems)
        {
            int userId = GetUserId();
            if (userId <= 0) return Json(new { success = false });

            var cart = await GetOrCreateCartAsync(userId);
            foreach (var li in (localItems ?? new List<CartSyncItem>()).Where(x => x.Id > 0 && x.Qty > 0))
            {
                var existing = cart.CartItems.FirstOrDefault(c => c.ProductID == li.Id);
                if (existing != null)
                {
                    // Lấy số lượng lớn hơn để không bị cộng dồn lặp lại mỗi lần tải trang
                    existing.Quantity = Math.Max(existing.Quantity, li.Qty);
                }
                else if (await _context.Products.AnyAsync(p => p.ProductID == li.Id))
                {
                    cart.CartItems.Add(new CartItem { CartID = cart.CartID, ProductID = li.Id, Quantity = li.Qty });
                }
            }

            cart.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
            return Json(new { success = true, items = await BuildCartDtoAsync(cart) });
        }

        // POST: /api/cart/save  -> ghi đè toàn bộ giỏ server bằng giỏ hiện tại trên máy
        [HttpPost("save")]
        public async Task<IActionResult> Save([FromBody] List<CartSyncItem> items)
        {
            int userId = GetUserId();
            if (userId <= 0) return Json(new { success = false });

            var cart = await GetOrCreateCartAsync(userId);
            var incoming = (items ?? new List<CartSyncItem>())
                .Where(x => x.Id > 0 && x.Qty > 0)
                .GroupBy(x => x.Id)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Qty));

            // Xóa các món không còn trong giỏ
            var toRemove = cart.CartItems.Where(c => !incoming.ContainsKey(c.ProductID)).ToList();
            _context.CartItems.RemoveRange(toRemove);

            var validIds = await _context.Products
                .Where(p => incoming.Keys.Contains(p.ProductID))
                .Select(p => p.ProductID)
                .ToListAsync();

            foreach (var pid in validIds)
            {
                var existing = cart.CartItems.FirstOrDefault(c => c.ProductID == pid);
                if (existing != null) existing.Quantity = incoming[pid];
                else cart.CartItems.Add(new CartItem { CartID = cart.CartID, ProductID = pid, Quantity = incoming[pid] });
            }

            cart.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
    }

    public class CartSyncItem
    {
        public int Id { get; set; }
        public int Qty { get; set; }
    }
}
