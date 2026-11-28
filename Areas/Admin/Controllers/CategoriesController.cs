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
                .Include(c => c.Products)
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.CategoryID)
                .ToListAsync();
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
        public async Task<IActionResult> Create(Category category)
        {
            if (ModelState.IsValid)
            {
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
        public async Task<IActionResult> Edit(int id, Category category)
        {
            if (id != category.CategoryID) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(category);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"Cập nhật danh mục [{category.CategoryName}] thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Categories.Any(e => e.CategoryID == category.CategoryID)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: Admin/Categories/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var category = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(m => m.CategoryID == id);

            if (category == null) return NotFound();

            return View(category);
        }

        // POST: Admin/Categories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.CategoryID == id);

            if (category != null)
            {
                if (category.Products != null && category.Products.Any())
                {
                    TempData["Error"] = $"Không thể xóa danh mục [{category.CategoryName}] vì đang có {category.Products.Count} sản phẩm trực thuộc! Vui lòng chuyển hoặc xóa các sản phẩm đó trước.";
                    return RedirectToAction(nameof(Index));
                }

                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã xóa danh mục [{category.CategoryName}] thành công!";
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/Categories/MoveUp/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MoveUp(int id)
        {
            var list = await _context.Categories
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.CategoryID)
                .ToListAsync();

            for (int i = 0; i < list.Count; i++)
            {
                list[i].DisplayOrder = i + 1;
            }

            var currentIndex = list.FindIndex(c => c.CategoryID == id);
            if (currentIndex > 0)
            {
                var prevItem = list[currentIndex - 1];
                var currentItem = list[currentIndex];

                var tempOrder = currentItem.DisplayOrder;
                currentItem.DisplayOrder = prevItem.DisplayOrder;
                prevItem.DisplayOrder = tempOrder;

                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã đẩy danh mục [{currentItem.CategoryName}] lên trên!";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/Categories/MoveDown/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MoveDown(int id)
        {
            var list = await _context.Categories
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.CategoryID)
                .ToListAsync();

            for (int i = 0; i < list.Count; i++)
            {
                list[i].DisplayOrder = i + 1;
            }

            var currentIndex = list.FindIndex(c => c.CategoryID == id);
            if (currentIndex >= 0 && currentIndex < list.Count - 1)
            {
                var nextItem = list[currentIndex + 1];
                var currentItem = list[currentIndex];

                var tempOrder = currentItem.DisplayOrder;
                currentItem.DisplayOrder = nextItem.DisplayOrder;
                nextItem.DisplayOrder = tempOrder;

                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã đẩy danh mục [{currentItem.CategoryName}] xuống dưới!";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/Categories/UpdateOrder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOrder(int id, int newOrder)
        {
            var item = await _context.Categories.FindAsync(id);
            if (item != null)
            {
                item.DisplayOrder = newOrder;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã cập nhật thứ tự danh mục [{item.CategoryName}] thành {newOrder}!";
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/Categories/ToggleStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var item = await _context.Categories.FindAsync(id);
            if (item != null)
            {
                item.IsActive = !item.IsActive;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã chuyển trạng thái danh mục [{item.CategoryName}] sang [{(item.IsActive ? "Hiển thị" : "Ẩn")}]!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
