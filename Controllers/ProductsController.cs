using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
            var query = _context.Products.Include(p => p.Category).AsQueryable();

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

            // Sản phẩm liên quan cùng danh mục
            ViewBag.RelatedProducts = await _context.Products
                .Where(p => p.CategoryID == product.CategoryID && p.ProductID != product.ProductID)
                .OrderByDescending(p => p.ProductID)
                .Take(4)
                .ToListAsync();

            return View(product);
        }
    }
}
