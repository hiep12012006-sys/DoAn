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
    public class ProductsController : Controller
    {
        private readonly DataContext _context;
        private readonly PromotionService _promo;

        public ProductsController(DataContext context, PromotionService promo)
        {
            _context = context;
            _promo = promo;
        }

        // GET: /sanpham
        [HttpGet]
        [Route("sanpham")]
        [Route("Products")]
        [Route("cua-hang.html")] // Hỗ trợ cả link cũ tự chuyển sang giao diện mới
        public async Task<IActionResult> Index(string? cat, int? catId, string? search, string? sort, decimal? maxPrice)
        {
            // Chỉ hiển thị sản phẩm thuộc danh mục đang bật (IsActive) ở storefront,
            // tránh việc ẩn danh mục nhưng sản phẩm vẫn lộ qua link trực tiếp/tìm kiếm.
            var query = _context.Products.Include(p => p.Category)
                .Where(p => p.Category != null && p.Category.IsActive)
                .AsQueryable();

            // 1. Lọc theo danh mục (theo ID hoặc theo tên danh mục)
            if (catId.HasValue && catId.Value > 0)
            {
                query = query.Where(p => p.CategoryID == catId.Value);
            }
            else if (!string.IsNullOrWhiteSpace(cat))
            {
                var catClean = cat.Trim();
                query = query.Where(p => p.Category != null && p.Category.CategoryName == catClean);
            }

            // 2. Lọc theo từ khóa tìm kiếm
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(p => p.ProductName.ToLower().Contains(term) ||
                                         (p.Description != null && p.Description.ToLower().Contains(term)));
            }

            // 3. Lọc theo mức giá tối đa
            if (maxPrice.HasValue && maxPrice.Value > 0)
            {
                query = query.Where(p => p.Price <= maxPrice.Value);
            }

            // 4. Sắp xếp
            switch (sort)
            {
                case "asc":
                    query = query.OrderBy(p => p.Price);
                    break;
                case "desc":
                    query = query.OrderByDescending(p => p.Price);
                    break;
                case "new":
                    query = query.OrderByDescending(p => p.ProductID);
                    break;
                default:
                    query = query.OrderByDescending(p => p.ProductID); // Mặc định hiển thị sản phẩm mới nhất lên đầu
                    break;
            }

            ViewBag.Categories = await _context.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.CategoryID)
                .ToListAsync();
            ViewBag.CurrentCat = cat;
            ViewBag.CurrentCatId = catId;
            ViewBag.CurrentSearch = search;
            ViewBag.CurrentSort = sort ?? "default";
            ViewBag.CurrentMaxPrice = maxPrice;

            var products = await query.ToListAsync();
            var sales = await _promo.GetActiveSalesAsync();

            decimal EffectivePrice(Products p) => sales.TryGetValue(p.ProductID, out var s) ? s.SalePrice : p.Price;

            if (maxPrice.HasValue && maxPrice.Value > 0)
            {
                // Lọc lại theo giá thực tế (bao gồm sản phẩm đang Sale lọt vào khoảng giá)
                var allMatched = await _context.Products.Include(p => p.Category)
                    .Where(p => (!catId.HasValue || catId.Value <= 0 || p.CategoryID == catId.Value)
                             && (string.IsNullOrWhiteSpace(cat) || (p.Category != null && p.Category.CategoryName == cat.Trim())))
                    .ToListAsync();
                if (!string.IsNullOrWhiteSpace(search))
                {
                    var term = search.Trim().ToLower();
                    allMatched = allMatched.Where(p => p.ProductName.ToLower().Contains(term) ||
                                                       (p.Description != null && p.Description.ToLower().Contains(term))).ToList();
                }
                products = allMatched.Where(p => EffectivePrice(p) <= maxPrice.Value).ToList();
            }

            if (sort == "asc")
                products = products.OrderBy(EffectivePrice).ToList();
            else if (sort == "desc")
                products = products.OrderByDescending(EffectivePrice).ToList();

            return View(products);
        }

        // GET: /sanpham/chitiet/5
        [HttpGet]
        [Route("sanpham/chitiet/{id:int}")]
        [Route("chi-tiet.html")]
        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.ProductID == id);

            if (product == null)
            {
                return NotFound();
            }

            // Danh mục đã bị ẩn thì không cho xem chi tiết qua link trực tiếp
            if (product.Category != null && !product.Category.IsActive)
            {
                return NotFound();
            }

            // Sản phẩm liên quan cùng danh mục
            ViewBag.RelatedProducts = await _context.Products
                .Where(p => p.CategoryID == product.CategoryID && p.ProductID != product.ProductID)
                .OrderByDescending(p => p.ProductID)
                .Take(4)
                .ToListAsync();

            // Đánh giá từ CSDL
            var reviews = await _context.ProductReviews
                .Include(r => r.User)
                .Where(r => r.ProductID == id)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
            ViewBag.Reviews = reviews;

            // Kiểm tra khách đã đăng nhập & từng mua thành công sản phẩm này chưa
            bool canReview = false;
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userIdStr, out int uid) && uid > 0)
            {
                canReview = await _context.OrderItems
                    .Include(oi => oi.Order)
                    .AnyAsync(oi => oi.ProductID == id
                                    && oi.Order != null
                                    && oi.Order.UserID == uid
                                    && oi.Order.Status == "Hoàn thành");
            }
            ViewBag.CanReview = canReview;

            return View(product);
        }

        public class AddReviewRequest
        {
            public int ProductID { get; set; }
            public int Rating { get; set; } = 5;
            public string Comment { get; set; } = string.Empty;
        }

        [HttpPost]
        [Authorize]
        [Route("sanpham/danhgia")]
        public async Task<IActionResult> AddReview([FromBody] AddReviewRequest req)
        {
            if (req == null || req.ProductID <= 0 || string.IsNullOrWhiteSpace(req.Comment))
                return BadRequest(new { message = "Vui lòng nhập nội dung đánh giá." });

            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int uid) || uid <= 0)
                return Unauthorized(new { message = "Vui lòng đăng nhập để đánh giá." });

            bool hasBought = await _context.OrderItems
                .Include(oi => oi.Order)
                .AnyAsync(oi => oi.ProductID == req.ProductID
                                && oi.Order != null
                                && oi.Order.UserID == uid
                                && oi.Order.Status == "Hoàn thành");

            if (!hasBought)
                return BadRequest(new { message = "Bạn cần hoàn thành ít nhất 1 đơn hàng chứa sản phẩm này để gửi đánh giá." });

            int rating = Math.Clamp(req.Rating, 1, 5);
            var review = new ProductReview
            {
                ProductID = req.ProductID,
                UserID = uid,
                Rating = rating,
                Comment = req.Comment.Trim(),
                CreatedAt = DateTime.Now
            };

            _context.ProductReviews.Add(review);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                ok = true,
                author = User.Identity?.Name ?? "Khách hàng",
                rating = review.Rating,
                comment = review.Comment,
                createdAt = review.CreatedAt.ToString("dd-MM-yyyy HH:mm")
            });
        }
    }
}
