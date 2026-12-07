using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DoAn.Utilities;
using DoAn.Models;

namespace DoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly DataContext _context;

        public UsersController(DataContext context)
        {
            _context = context;
        }

        // GET: Admin/Users
        public async Task<IActionResult> Index(string? search, int? roleId, string? status)
        {
            var query = _context.Users.Include(u => u.Role).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(u =>
                    u.FullName.ToLower().Contains(term) ||
                    (u.Username != null && u.Username.ToLower().Contains(term)) ||
                    (u.Email != null && u.Email.ToLower().Contains(term)) ||
                    (u.Phone != null && u.Phone.Contains(term)));
            }

            if (roleId.HasValue && roleId.Value > 0)
            {
                query = query.Where(u => u.RoleID == roleId.Value);
            }

            if (status == "active") query = query.Where(u => u.IsActive);
            else if (status == "locked") query = query.Where(u => !u.IsActive);

            ViewBag.Roles = await _context.Roles.OrderBy(r => r.RoleID).ToListAsync();
            ViewBag.Search = search;
            ViewBag.RoleId = roleId;
            ViewBag.Status = status;

            // Thống kê số đơn mỗi khách
            var orderStats = await _context.Orders
                .Where(o => o.UserID > 0 && o.Status != "Đã hủy")
                .GroupBy(o => o.UserID)
                .Select(g => new { UserID = g.Key, Count = g.Count(), Total = g.Sum(x => x.TotalAmount) })
                .ToListAsync();

            ViewBag.OrderCounts = orderStats.ToDictionary(x => x.UserID, x => x.Count);
            ViewBag.OrderTotals = orderStats.ToDictionary(x => x.UserID, x => x.Total);

            var users = await query.OrderBy(u => u.RoleID).ThenByDescending(u => u.UserID).ToListAsync();
            return View(users);
        }

        // GET: Admin/Users/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.RoleID = new SelectList(await _context.Roles.OrderBy(r => r.RoleID).ToListAsync(), "RoleID", "RoleName", 2);
            return View(new User { IsActive = true, RoleID = 2 });
        }

        // POST: Admin/Users/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(User model, string? PlainPassword)
        {
            ModelState.Remove("PasswordHash");

            if (string.IsNullOrWhiteSpace(model.Username))
                ModelState.AddModelError("Username", "Vui lòng nhập tên đăng nhập.");
            else if (await _context.Users.AnyAsync(u => u.Username == model.Username.Trim()))
                ModelState.AddModelError("Username", "Tên đăng nhập đã tồn tại.");

            if (string.IsNullOrWhiteSpace(PlainPassword) || PlainPassword.Length < 4)
                ModelState.AddModelError("PlainPassword", "Mật khẩu tối thiểu 4 ký tự.");

            if (ModelState.IsValid)
            {
                model.Username = model.Username!.Trim();
                model.PasswordHash = SecurityHelper.HashMD5(PlainPassword!);
                model.CreatedAt = DateTime.Now;
                _context.Users.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã tạo tài khoản [{model.Username}] thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.RoleID = new SelectList(await _context.Roles.OrderBy(r => r.RoleID).ToListAsync(), "RoleID", "RoleName", model.RoleID);
            return View(model);
        }

        // GET: Admin/Users/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            ViewBag.RoleID = new SelectList(await _context.Roles.OrderBy(r => r.RoleID).ToListAsync(), "RoleID", "RoleName", user.RoleID);
            return View(user);
        }

        // POST: Admin/Users/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, User model, string? NewPassword)
        {
            if (id != model.UserID) return NotFound();
            ModelState.Remove("PasswordHash");

            var existing = await _context.Users.FindAsync(id);
            if (existing == null) return NotFound();

            if (!string.IsNullOrWhiteSpace(model.Username) &&
                await _context.Users.AnyAsync(u => u.UserID != id && u.Username == model.Username.Trim()))
            {
                ModelState.AddModelError("Username", "Tên đăng nhập đã được tài khoản khác sử dụng.");
            }

            if (ModelState.IsValid)
            {
                existing.Username = model.Username?.Trim();
                existing.FullName = model.FullName;
                existing.Email = model.Email;
                existing.Phone = model.Phone;
                existing.RoleID = model.RoleID;
                existing.IsActive = model.IsActive;

                if (!string.IsNullOrWhiteSpace(NewPassword))
                {
                    existing.PasswordHash = SecurityHelper.HashMD5(NewPassword);
                }

                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã cập nhật tài khoản [{existing.FullName}]!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.RoleID = new SelectList(await _context.Roles.OrderBy(r => r.RoleID).ToListAsync(), "RoleID", "RoleName", model.RoleID);
            return View(model);
        }

        // POST: Admin/Users/ToggleActive/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var currentIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(currentIdStr, out int currentId) && currentId == id)
            {
                TempData["Error"] = "Không thể tự khóa tài khoản của chính bạn.";
                return RedirectToAction(nameof(Index));
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();
            TempData["Success"] = user.IsActive
                ? $"Đã mở khóa tài khoản [{user.FullName}]."
                : $"Đã khóa tài khoản [{user.FullName}].";

            return RedirectToAction(nameof(Index));
        }
    }
}
