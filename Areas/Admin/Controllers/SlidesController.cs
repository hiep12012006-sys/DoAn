using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoAn.Models;

namespace DoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Staff")]
    public class SlidesController : Controller
    {
        private readonly DataContext _context;
        private readonly IWebHostEnvironment _env;

        public SlidesController(DataContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Admin/Slides
        public async Task<IActionResult> Index(string? search)
        {
            var query = _context.Slides.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(s => s.Title.ToLower().Contains(term) ||
                                         (s.SubTitle != null && s.SubTitle.ToLower().Contains(term)));
            }

            ViewBag.Search = search;
            var list = await query
                .OrderBy(s => s.DisplayOrder ?? int.MaxValue)
                .ThenBy(s => s.SlideID)
                .ToListAsync();

            return View(list);
        }

        // GET: Admin/Slides/Create
        public async Task<IActionResult> Create()
        {
            int nextOrder = (await _context.Slides.MaxAsync(s => (int?)s.DisplayOrder) ?? 0) + 1;
            return View(new Slide { DisplayOrder = nextOrder, IsActive = true, Link = "/sanpham" });
        }

        // POST: Admin/Slides/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Slide model, IFormFile? ImageFile)
        {
            if (ModelState.IsValid)
            {
                var uploadedPath = await SaveSlideImageAsync(ImageFile);
                if (!string.IsNullOrEmpty(uploadedPath))
                {
                    model.Image = uploadedPath;
                }

                _context.Slides.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã thêm slide [{model.Title}] thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: Admin/Slides/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var slide = await _context.Slides.FindAsync(id);
            if (slide == null) return NotFound();
            return View(slide);
        }

        // POST: Admin/Slides/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Slide model, IFormFile? ImageFile)
        {
            if (id != model.SlideID) return NotFound();

            if (ModelState.IsValid)
            {
                var uploadedPath = await SaveSlideImageAsync(ImageFile);
                if (!string.IsNullOrEmpty(uploadedPath))
                {
                    model.Image = uploadedPath;
                }

                _context.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã cập nhật slide [{model.Title}] thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // POST: Admin/Slides/ToggleStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var slide = await _context.Slides.FindAsync(id);
            if (slide == null) return NotFound();

            slide.IsActive = !slide.IsActive;
            await _context.SaveChangesAsync();
            return Json(new { ok = true, isActive = slide.IsActive });
        }

        // POST: Admin/Slides/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var slide = await _context.Slides.FindAsync(id);
            if (slide == null) return NotFound();

            _context.Slides.Remove(slide);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Đã xóa slide [{slide.Title}]!";
            return RedirectToAction(nameof(Index));
        }

        private async Task<string?> SaveSlideImageAsync(IFormFile? imageFile)
        {
            if (imageFile == null || imageFile.Length == 0) return null;

            var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
            var ext = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
            if (!allowed.Contains(ext)) return null;

            var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", "slides");
            if (!Directory.Exists(uploadsDir))
                Directory.CreateDirectory(uploadsDir);

            var fileName = $"slide_{Guid.NewGuid():N}{ext}";
            var filePath = Path.Combine(uploadsDir, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            return "/uploads/slides/" + fileName;
        }
    }
}
