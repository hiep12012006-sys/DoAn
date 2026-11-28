using System;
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
    public class VouchersController : Controller
    {
        private readonly DataContext _context;

        public VouchersController(DataContext context)
        {
            _context = context;
        }

        // GET: /Admin/Vouchers
        public async Task<IActionResult> Index(string? search, string? type)
        {
            ViewBag.TotalCount = await _context.Vouchers.CountAsync();
            ViewBag.ProductCount = await _context.Vouchers.CountAsync(v => v.VoucherType == "PRODUCT");
            ViewBag.ShippingCount = await _context.Vouchers.CountAsync(v => v.VoucherType == "SHIPPING");
            ViewBag.ActiveCount = await _context.Vouchers.CountAsync(v => v.IsActive);

            var query = _context.Vouchers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(v => v.Code.ToLower().Contains(s) || v.Title.ToLower().Contains(s));
            }

            if (!string.IsNullOrWhiteSpace(type) && type != "ALL")
            {
                query = query.Where(v => v.VoucherType == type);
            }

            ViewBag.Search = search;
            ViewBag.CurrentType = type ?? "ALL";

            var list = await query.OrderByDescending(v => v.VoucherID).ToListAsync();
            return View(list);
        }

        // GET: /Admin/Vouchers/Create
        public IActionResult Create()
        {
            var voucher = new Voucher
            {
                VoucherType = "PRODUCT",
                DiscountType = "FIXED",
                DiscountValue = 10000,
                MinOrderAmount = 50000,
                TotalQuantity = 100,
                RemainingQuantity = 100,
                MaxPerUser = 3,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(30),
                IsActive = true
            };
            return View(voucher);
        }

        // POST: /Admin/Vouchers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Voucher model)
        {
            if (ModelState.IsValid)
            {
                var codeUpper = model.Code.Trim().ToUpper();
                if (await _context.Vouchers.AnyAsync(v => v.Code == codeUpper))
                {
                    ModelState.AddModelError("Code", "Mã voucher này đã tồn tại trong hệ thống!");
                    return View(model);
                }

                model.Code = codeUpper;
                model.RemainingQuantity = model.TotalQuantity;
                model.CreatedAt = DateTime.Now;

                _context.Vouchers.Add(model);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Đã tạo mới voucher [{model.Code}] thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: /Admin/Vouchers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var voucher = await _context.Vouchers.FindAsync(id);
            if (voucher == null) return NotFound();

            return View(voucher);
        }

        // POST: /Admin/Vouchers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Voucher model)
        {
            if (id != model.VoucherID) return NotFound();

            if (ModelState.IsValid)
            {
                var codeUpper = model.Code.Trim().ToUpper();
                if (await _context.Vouchers.AnyAsync(v => v.Code == codeUpper && v.VoucherID != id))
                {
                    ModelState.AddModelError("Code", "Mã voucher này bị trùng với voucher khác!");
                    return View(model);
                }

                var existing = await _context.Vouchers.FindAsync(id);
                if (existing == null) return NotFound();

                existing.Code = codeUpper;
                existing.Title = model.Title;
                existing.VoucherType = model.VoucherType;
                existing.DiscountType = model.DiscountType;
                existing.DiscountValue = model.DiscountValue;
                existing.MinOrderAmount = model.MinOrderAmount;
                existing.MaxDiscount = model.MaxDiscount;
                existing.TotalQuantity = model.TotalQuantity;
                existing.RemainingQuantity = model.RemainingQuantity;
                existing.MaxPerUser = model.MaxPerUser;
                existing.StartDate = model.StartDate;
                existing.EndDate = model.EndDate;
                existing.IsActive = model.IsActive;

                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã cập nhật voucher [{existing.Code}] thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // POST: /Admin/Vouchers/ToggleStatus/5
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var voucher = await _context.Vouchers.FindAsync(id);
            if (voucher != null)
            {
                voucher.IsActive = !voucher.IsActive;
                await _context.SaveChangesAsync();
                return Json(new { success = true, isActive = voucher.IsActive });
            }
            return Json(new { success = false, message = "Không tìm thấy voucher" });
        }

        // POST: /Admin/Vouchers/Delete/5
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var voucher = await _context.Vouchers.FindAsync(id);
            if (voucher != null)
            {
                _context.Vouchers.Remove(voucher);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã xóa voucher [{voucher.Code}] thành công!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
