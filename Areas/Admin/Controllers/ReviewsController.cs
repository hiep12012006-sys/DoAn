using System;
using System.Linq;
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
    public class ReviewsController : Controller
    {
        private readonly DataContext _context;

        public ReviewsController(DataContext context)
        {
            _context = context;
        }

        // GET: /Admin/Reviews
        public async Task<IActionResult> Index(string? search, int? rating, int? productId)
        {
            var allReviews = _context.ProductReviews.AsNoTracking();
            int totalCount = await allReviews.CountAsync();
            double avgRating = totalCount > 0 ? await allReviews.AverageAsync(r => (double)r.Rating) : 0;
            int fiveStarCount = await allReviews.CountAsync(r => r.Rating == 5);
            int lowStarCount = await allReviews.CountAsync(r => r.Rating <= 2);

            ViewBag.TotalReviews = totalCount;
            ViewBag.AverageRating = Math.Round(avgRating, 1);
            ViewBag.FiveStarCount = fiveStarCount;
            ViewBag.LowStarCount = lowStarCount;

            var query = _context.ProductReviews
                .Include(r => r.Product)
                .Include(r => r.User)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(r =>
                    (r.Comment != null && r.Comment.ToLower().Contains(term)) ||
                    (r.Product != null && r.Product.ProductName.ToLower().Contains(term)) ||
                    (r.User != null && (r.User.FullName.ToLower().Contains(term) ||
                                        (r.User.Username != null && r.User.Username.ToLower().Contains(term)))));
            }

            if (rating.HasValue && rating.Value >= 1 && rating.Value <= 5)
            {
                query = query.Where(r => r.Rating == rating.Value);
            }

            if (productId.HasValue && productId.Value > 0)
            {
                query = query.Where(r => r.ProductID == productId.Value);
            }

            var reviewedProducts = await _context.Products
                .AsNoTracking()
                .OrderBy(p => p.ProductName)
                .Select(p => new { p.ProductID, p.ProductName })
                .ToListAsync();

            ViewBag.Products = new SelectList(reviewedProducts, "ProductID", "ProductName", productId);
            ViewBag.Search = search;
            ViewBag.Rating = rating;
            ViewBag.ProductId = productId;

            var reviews = await query
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return View(reviews);
        }

        // POST: /Admin/Reviews/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, string? search, int? rating, int? productId)
        {
            var review = await _context.ProductReviews.FindAsync(id);
            if (review == null)
            {
                TempData["Error"] = "Không tìm thấy bình luận cần xóa.";
                return RedirectToAction(nameof(Index), new { search, rating, productId });
            }

            _context.ProductReviews.Remove(review);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Đã xóa bình luận #{id} thành công!";
            return RedirectToAction(nameof(Index), new { search, rating, productId });
        }
    }
}
