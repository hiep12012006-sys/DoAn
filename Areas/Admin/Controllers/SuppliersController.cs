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
    public class SuppliersController : Controller
    {
        private readonly DataContext _context;

        public SuppliersController(DataContext context)
        {
            _context = context;
        }

        // GET: Admin/Suppliers
        public async Task<IActionResult> Index(string? search)
        {
            var query = _context.Suppliers
                .Include(s => s.PurchaseReceipts)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(s => s.SupplierName.ToLower().Contains(term) ||
                                         (s.Phone != null && s.Phone.Contains(term)) ||
                                         (s.Email != null && s.Email.ToLower().Contains(term)));
            }

            ViewBag.CurrentSearch = search;
            var list = await query.OrderByDescending(s => s.SupplierID).ToListAsync();
            return View(list);
        }

        // GET: Admin/Suppliers/Create
        public IActionResult Create()
        {
            return View(new Supplier());
        }

        // POST: Admin/Suppliers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Supplier supplier)
        {
            if (ModelState.IsValid)
            {
                _context.Add(supplier);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Thêm nhà cung cấp [{supplier.SupplierName}] thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(supplier);
        }

        // GET: Admin/Suppliers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier == null) return NotFound();

            return View(supplier);
        }

        // POST: Admin/Suppliers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Supplier supplier)
        {
            if (id != supplier.SupplierID) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(supplier);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"Cập nhật nhà cung cấp [{supplier.SupplierName}] thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Suppliers.Any(e => e.SupplierID == supplier.SupplierID)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(supplier);
        }

        // GET: Admin/Suppliers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var supplier = await _context.Suppliers
                .Include(s => s.PurchaseReceipts)
                .FirstOrDefaultAsync(s => s.SupplierID == id);

            if (supplier == null) return NotFound();

            return View(supplier);
        }

        // POST: Admin/Suppliers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var supplier = await _context.Suppliers
                .Include(s => s.PurchaseReceipts)
                .FirstOrDefaultAsync(s => s.SupplierID == id);

            if (supplier != null)
            {
                if (supplier.PurchaseReceipts != null && supplier.PurchaseReceipts.Any())
                {
                    TempData["Error"] = $"Không thể xóa nhà cung cấp [{supplier.SupplierName}] vì đang có {supplier.PurchaseReceipts.Count} phiếu nhập kho liên kết! Vui lòng kiểm tra lại.";
                    return RedirectToAction(nameof(Index));
                }

                _context.Suppliers.Remove(supplier);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã xóa nhà cung cấp [{supplier.SupplierName}] thành công!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
