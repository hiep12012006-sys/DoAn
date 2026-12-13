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
    public class CategoriesController : Controller
    {
        private readonly DataContext _context;

        public CategoriesController(DataContext context)
        {
            _context = context;
        }

        // GET: Admin/Categories
        public async Task<IActionResult> Index()
        {
            var list = await _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.CategoryID)
                .ToListAsync();

            // Đếm sản phẩm bằng query riêng thay vì Include toàn bộ Products
            // (trước đây tải mọi sản phẩm của mọi danh mục chỉ để hiển thị số đếm).
            ViewBag.ProductCounts = await _context.Products
                .AsNoTracking()
                .GroupBy(p => p.CategoryID)
                .Select(g => new { CategoryID = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.CategoryID, x => x.Count);

            return View(list);
        }

        // GET: Admin/Categories/Create
        public async Task<IActionResult> Create()
        {
            var maxOrder = await _context.Categories.MaxAsync(c => (int?)c.DisplayOrder) ?? 0;
            return View(new Category { IsActive = true, DisplayOrder = maxOrder + 1 });
        }

        // POST: Admin/Categories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CategoryName,Description,IsActive")] Category category)
        {
            ApplyTrim(category);

            if (ModelState.IsValid)
            {
                if (await HasDuplicateNameAsync(category.CategoryName, excludeId: 0))
                {
                    ModelState.AddModelError(nameof(category.CategoryName), "Tên danh mục này đã tồn tại. Vui lòng chọn tên khác!");
                    return View(category);
                }

                var maxOrder = await _context.Categories.MaxAsync(c => (int?)c.DisplayOrder) ?? 0;
                category.DisplayOrder = maxOrder + 1;

                _context.Add(category);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Thêm danh mục [{category.CategoryName}] thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: Admin/Categories/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();

            return View(category);
        }

        // POST: Admin/Categories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CategoryName,Description,IsActive")] Category input)
        {
            var existing = await _context.Categories.FindAsync(id);
            if (existing == null) return NotFound();

            ApplyTrim(input);
            input.CategoryID = id;

            if (!ModelState.IsValid)
            {
                return View(input);
            }

            if (await HasDuplicateNameAsync(input.CategoryName, excludeId: id))
            {
                ModelState.AddModelError(nameof(input.CategoryName), "Tên danh mục này đã tồn tại. Vui lòng chọn tên khác!");
                return View(input);
            }

            // Chỉ copy các trường cho phép lên entity đang tracked thay vì
            // Update() toàn bộ graph từ dữ liệu bind (tránh overposting).
            existing.CategoryName = input.CategoryName;
            existing.Description = input.Description;
            existing.IsActive = input.IsActive;

            try
            {
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Cập nhật danh mục [{existing.CategoryName}] thành công!";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Categories.AnyAsync(e => e.CategoryID == id)) return NotFound();
                TempData["Error"] = "Danh mục vừa bị thay đổi bởi người khác. Vui lòng tải lại trang và thử lại!";
                return RedirectToAction(nameof(Edit), new { id });
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Categories/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var category = await _context.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.CategoryID == id);

            if (category == null) return NotFound();

            // Chỉ đếm số sản phẩm, không Include toàn bộ collection Products
            ViewBag.ProductCount = await _context.Products
                .AsNoTracking()
                .CountAsync(p => p.CategoryID == id.Value);

            return View(category);
        }

        // POST: Admin/Categories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                TempData["Error"] = "Danh mục không tồn tại hoặc đã bị xóa trước đó.";
                return RedirectToAction(nameof(Index));
            }

            var name = category.CategoryName;
            var productCount = await _context.Products
                .AsNoTracking()
                .CountAsync(p => p.CategoryID == id);
            if (productCount > 0)
            {
                TempData["Error"] = $"Không thể xóa danh mục [{name}] vì đang có {productCount} sản phẩm trực thuộc! Vui lòng chuyển hoặc xóa các sản phẩm đó trước.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // FK ở DB chặn xóa (vd: sản phẩm được thêm vào giữa lúc kiểm tra và lưu)
                TempData["Error"] = $"Không thể xóa danh mục [{name}] vì còn sản phẩm trực thuộc. Vui lòng chuyển hoặc xóa các sản phẩm đó trước.";
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = $"Đã xóa danh mục [{name}] thành công!";
            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/Categories/MoveUp/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> MoveUp(int id) => MoveCategory(id, direction: -1);

        // POST: Admin/Categories/MoveDown/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> MoveDown(int id) => MoveCategory(id, direction: 1);

        private async Task<IActionResult> MoveCategory(int id, int direction)
        {
            var list = await _context.Categories
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.CategoryID)
                .ToListAsync();

            var currentIndex = list.FindIndex(c => c.CategoryID == id);
            if (currentIndex < 0)
            {
                TempData["Error"] = "Danh mục không tồn tại hoặc đã bị xóa trước đó.";
                return RedirectToAction(nameof(Index));
            }

            var targetIndex = currentIndex + direction;
            if (targetIndex < 0 || targetIndex >= list.Count)
            {
                TempData["Error"] = direction < 0
                    ? $"Danh mục [{list[currentIndex].CategoryName}] đã ở đầu danh sách, không thể đẩy lên nữa."
                    : $"Danh mục [{list[currentIndex].CategoryName}] đã ở cuối danh sách, không thể đẩy xuống nữa.";
                return RedirectToAction(nameof(Index));
            }

            // Chuẩn hóa toàn bộ về 1..n (xóa các khoảng trống/trùng lặp cũ) rồi hoán đổi 2 vị trí kề nhau
            for (int i = 0; i < list.Count; i++)
            {
                list[i].DisplayOrder = i + 1;
            }

            var currentItem = list[currentIndex];
            var neighborItem = list[targetIndex];
            (neighborItem.DisplayOrder, currentItem.DisplayOrder) = (currentItem.DisplayOrder, neighborItem.DisplayOrder);

            await _context.SaveChangesAsync();
            TempData["Success"] = direction < 0
                ? $"Đã đẩy danh mục [{currentItem.CategoryName}] lên trên!"
                : $"Đã đẩy danh mục [{currentItem.CategoryName}] xuống dưới!";
            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/Categories/UpdateOrder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOrder(int id, int newOrder)
        {
            var item = await _context.Categories.FindAsync(id);
            if (item == null)
            {
                TempData["Error"] = "Danh mục không tồn tại hoặc đã bị xóa trước đó.";
                return RedirectToAction(nameof(Index));
            }

            var categoryCount = await _context.Categories.CountAsync();
            if (!IsValidDisplayOrder(newOrder, categoryCount))
            {
                TempData["Error"] = $"Thứ tự phải từ 1 đến {categoryCount}. Vui lòng nhập lại!";
                return RedirectToAction(nameof(Index));
            }

            var takenBy = await _context.Categories
                .AsNoTracking()
                .Where(c => c.CategoryID != id && c.DisplayOrder == newOrder)
                .Select(c => c.CategoryName)
                .FirstOrDefaultAsync();
            if (takenBy != null)
            {
                TempData["Error"] = $"Thứ tự {newOrder} đã được danh mục [{takenBy}] sử dụng. Vui lòng chọn số khác hoặc dùng nút Lên/Xuống!";
                return RedirectToAction(nameof(Index));
            }

            item.DisplayOrder = newOrder;
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Đã cập nhật thứ tự danh mục [{item.CategoryName}] thành {newOrder}!";
            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/Categories/ToggleStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var item = await _context.Categories.FindAsync(id);
            if (item == null)
            {
                TempData["Error"] = "Danh mục không tồn tại hoặc đã bị xóa trước đó.";
                return RedirectToAction(nameof(Index));
            }

            item.IsActive = !item.IsActive;
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Đã chuyển trạng thái danh mục [{item.CategoryName}] sang [{(item.IsActive ? "Hiển thị" : "Ẩn")}]!";
            return RedirectToAction(nameof(Index));
        }

        // ─── Helpers ─────────────────────────────────────────────────────────────

        private static void ApplyTrim(Category category)
        {
            category.CategoryName = category.CategoryName?.Trim() ?? string.Empty;
            category.Description = string.IsNullOrWhiteSpace(category.Description)
                ? null
                : category.Description.Trim();
        }

        private async Task<bool> HasDuplicateNameAsync(string trimmedName, int excludeId)
        {
            if (string.IsNullOrWhiteSpace(trimmedName)) return false;

            var existing = await _context.Categories
                .AsNoTracking()
                .Select(c => new Category { CategoryID = c.CategoryID, CategoryName = c.CategoryName })
                .ToListAsync();
            return IsDuplicateCategoryName(trimmedName, existing, excludeId);
        }

        /// <summary>Trùng tên (không phân biệt hoa/thường, sau khi Trim), trừ chính danh mục đang sửa.</summary>
        private static bool IsDuplicateCategoryName(string trimmedName, IEnumerable<Category> existing, int excludeId)
        {
            if (string.IsNullOrWhiteSpace(trimmedName)) return false;

            return existing.Any(c => c.CategoryID != excludeId
                && string.Equals(c.CategoryName?.Trim(), trimmedName.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Thứ tự nhập trực tiếp ở trang danh sách phải nằm trong 1..tổng số danh mục.</summary>
        private static bool IsValidDisplayOrder(int order, int categoryCount)
            => order >= 1 && order <= Math.Max(categoryCount, 1);
    }
}
