using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoAn.Models;

namespace DoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Staff")]
    public class MenusController : Controller
    {
        private readonly DataContext _context;

        public MenusController(DataContext context)
        {
            _context = context;
        }

        // GET: Admin/Menus
        public async Task<IActionResult> Index()
        {
            var list = await _context.Menus
                .OrderBy(m => m.MenuOrder ?? 999)
                .ThenBy(m => m.MenuID)
                .ToListAsync();
            return View(list);
        }

        // GET: Admin/Menus/Create
        public IActionResult Create()
        {
            return View(new tblMenu { IsActive = true, MenuOrder = 1, Levels = 1 });
        }

        // POST: Admin/Menus/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(tblMenu menu)
        {
            if (ModelState.IsValid)
            {
                if (string.IsNullOrWhiteSpace(menu.Link))
                {
                    menu.Link = "/" + (menu.ControllerName ?? "") + (string.IsNullOrEmpty(menu.ActionName) ? "" : "/" + menu.ActionName);
                }
                var maxOrder = await _context.Menus.MaxAsync(m => (int?)m.MenuOrder) ?? 0;
                menu.MenuOrder = maxOrder + 1;

                _context.Add(menu);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Thêm menu thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(menu);
        }

        // GET: Admin/Menus/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var menu = await _context.Menus.FindAsync(id);
            if (menu == null) return NotFound();

            return View(menu);
        }

        // POST: Admin/Menus/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, tblMenu menu)
        {
            if (id != menu.MenuID) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(menu);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Cập nhật menu thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Menus.Any(e => e.MenuID == menu.MenuID)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(menu);
        }

        // GET: Admin/Menus/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var menu = await _context.Menus.FirstOrDefaultAsync(m => m.MenuID == id);
            if (menu == null) return NotFound();

            return View(menu);
        }

        // POST: Admin/Menus/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var menu = await _context.Menus.FindAsync(id);
            if (menu != null)
            {
                _context.Menus.Remove(menu);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Đã xóa menu thành công!";
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/Menus/MoveUp/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MoveUp(int id)
        {
            var list = await _context.Menus
                .OrderBy(m => m.MenuOrder ?? 999)
                .ThenBy(m => m.MenuID)
                .ToListAsync();

            for (int i = 0; i < list.Count; i++)
            {
                list[i].MenuOrder = i + 1;
            }

            var currentIndex = list.FindIndex(m => m.MenuID == id);
            if (currentIndex > 0)
            {
                var prevItem = list[currentIndex - 1];
                var currentItem = list[currentIndex];

                var tempOrder = currentItem.MenuOrder;
                currentItem.MenuOrder = prevItem.MenuOrder;
                prevItem.MenuOrder = tempOrder;

                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã đẩy menu [{currentItem.MenuName}] lên trên!";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/Menus/MoveDown/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MoveDown(int id)
        {
            var list = await _context.Menus
                .OrderBy(m => m.MenuOrder ?? 999)
                .ThenBy(m => m.MenuID)
                .ToListAsync();

            for (int i = 0; i < list.Count; i++)
            {
                list[i].MenuOrder = i + 1;
            }

            var currentIndex = list.FindIndex(m => m.MenuID == id);
            if (currentIndex >= 0 && currentIndex < list.Count - 1)
            {
                var nextItem = list[currentIndex + 1];
                var currentItem = list[currentIndex];

                var tempOrder = currentItem.MenuOrder;
                currentItem.MenuOrder = nextItem.MenuOrder;
                nextItem.MenuOrder = tempOrder;

                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã đẩy menu [{currentItem.MenuName}] xuống dưới!";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/Menus/UpdateOrder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOrder(int id, int newOrder)
        {
            var item = await _context.Menus.FindAsync(id);
            if (item != null)
            {
                item.MenuOrder = newOrder;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã cập nhật thứ tự menu [{item.MenuName}] thành {newOrder}!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
