using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DoAn.Models;

namespace DoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Staff")]
    public class ProductsController : Controller
    {
        private readonly DataContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductsController(DataContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Admin/Products
        public async Task<IActionResult> Index(string? search, int? categoryId)
        {
            var query = _context.Products.Include(p => p.Category).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(p => p.ProductName.ToLower().Contains(term) ||
                                         (p.Description != null && p.Description.ToLower().Contains(term)));
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(p => p.CategoryID == categoryId.Value);
            }

            ViewBag.Categories = new SelectList(await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync(), "CategoryID", "CategoryName", categoryId);
            ViewBag.Search = search;
            ViewBag.CurrentCategory = categoryId;

            var list = await query.OrderByDescending(p => p.ProductID).ToListAsync();
            return View(list);
        }

        // GET: Admin/Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.ProductID == id);

            if (product == null) return NotFound();

            return View(product);
        }

        // GET: Admin/Products/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.CategoryID = new SelectList(await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync(), "CategoryID", "CategoryName");
            return View();
        }

        // POST: Admin/Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Products product, IFormFile? ImageFile)
        {
            if (ModelState.IsValid)
            {
                // Xử lý upload ảnh nếu người dùng chọn file từ máy tính
                if (ImageFile != null && ImageFile.Length > 0)
                {
                    var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", "products");
                    if (!Directory.Exists(uploadsDir))
                    {
                        Directory.CreateDirectory(uploadsDir);
                    }

                    var ext = Path.GetExtension(ImageFile.FileName).ToLower();
                    var allowedExts = new[] { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
                    if (!allowedExts.Contains(ext))
                    {
                        ModelState.AddModelError("ImageURL", "Chỉ chấp nhận file ảnh định dạng jpg, jpeg, png, webp, gif.");
                        ViewBag.CategoryID = new SelectList(await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync(), "CategoryID", "CategoryName", product.CategoryID);
                        return View(product);
                    }

                    var fileName = $"prod_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString("N").Substring(0, 8)}{ext}";
                    var filePath = Path.Combine(uploadsDir, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await ImageFile.CopyToAsync(stream);
                    }

                    product.ImageURL = "/uploads/products/" + fileName;
                }

                _context.Add(product);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã thêm sản phẩm \"{product.ProductName}\" thành công!";
                return RedirectToAction("Index", "Products", new { area = "Admin" });
            }

            ViewBag.CategoryID = new SelectList(await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync(), "CategoryID", "CategoryName", product.CategoryID);
            return View(product);
        }

        // GET: Admin/Products/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            ViewBag.CategoryID = new SelectList(await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync(), "CategoryID", "CategoryName", product.CategoryID);
            return View(product);
        }

        // POST: Admin/Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Products product, IFormFile? ImageFile)
        {
            if (id != product.ProductID) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Nếu chọn ảnh mới từ máy tính
                    if (ImageFile != null && ImageFile.Length > 0)
                    {
                        var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", "products");
                        if (!Directory.Exists(uploadsDir))
                        {
                            Directory.CreateDirectory(uploadsDir);
                        }

                        var ext = Path.GetExtension(ImageFile.FileName).ToLower();
                        var allowedExts = new[] { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
                        if (!allowedExts.Contains(ext))
                        {
                            ModelState.AddModelError("ImageURL", "Chỉ chấp nhận file ảnh định dạng jpg, jpeg, png, webp, gif.");
                            ViewBag.CategoryID = new SelectList(await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync(), "CategoryID", "CategoryName", product.CategoryID);
                            return View(product);
                        }

                        var fileName = $"prod_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString("N").Substring(0, 8)}{ext}";
                        var filePath = Path.Combine(uploadsDir, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await ImageFile.CopyToAsync(stream);
                        }

                        product.ImageURL = "/uploads/products/" + fileName;
                    }

                    _context.Update(product);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"Đã cập nhật sản phẩm \"{product.ProductName}\" thành công!";
                    return RedirectToAction("Index", "Products", new { area = "Admin" });
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.ProductID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            ViewBag.CategoryID = new SelectList(await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync(), "CategoryID", "CategoryName", product.CategoryID);
            return View(product);
        }

        // GET: Admin/Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.ProductID == id);

            if (product == null) return NotFound();

            return View(product);
        }

        // POST: Admin/Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã xóa sản phẩm \"{product.ProductName}\" thành công!";
            }
            return RedirectToAction("Index", "Products", new { area = "Admin" });
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.ProductID == id);
        }
    }
}
