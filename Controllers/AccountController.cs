using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoAn.Models;
using DoAn.Models.ViewModels;
using DoAn.Utilities;

namespace DoAn.Controllers
{
    public class AccountController : Controller
    {
        private readonly DataContext _context;
        private readonly IWebHostEnvironment _env;

        public AccountController(DataContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login(string? returnUrl)
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                if (User.IsInRole("Admin") || User.IsInRole("Staff"))
                {
                    return RedirectToAction("Index", "Home", new { area = "Admin" });
                }
                return RedirectToAction("Index", "Home");
            }

            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var inputUser = model.Username.Trim();
                var hashPass = SecurityHelper.HashMD5(model.Password);

                // Tìm user theo đúng cột Username (hoặc Email/SĐT nếu người dùng thích nhập)
                var user = await _context.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.Username == inputUser || u.Email == inputUser || u.Phone == inputUser);

                if (user == null || (user.PasswordHash != hashPass && user.PasswordHash != model.Password))
                {
                    ModelState.AddModelError(string.Empty, "Tên đăng nhập hoặc mật khẩu không chính xác.");
                    return View(model);
                }

                if (!user.IsActive)
                {
                    ModelState.AddModelError(string.Empty, "Tài khoản của bạn đã bị khóa. Vui lòng liên hệ quản trị viên.");
                    return View(model);
                }

                // Tạo danh sách Claims định danh người dùng
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                    new Claim(ClaimTypes.Name, user.FullName),
                    new Claim("Username", user.Username ?? ""),
                    new Claim(ClaimTypes.Email, user.Email ?? ""),
                    new Claim(ClaimTypes.MobilePhone, user.Phone ?? ""),
                    new Claim(ClaimTypes.Role, user.Role?.RoleName ?? "Customer")
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = model.RememberMe,
                    ExpiresUtc = model.RememberMe ? DateTimeOffset.UtcNow.AddDays(7) : DateTimeOffset.UtcNow.AddHours(8)
                };

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    authProperties);

                TempData["Success"] = $"Chào mừng bạn trở lại, {user.FullName}!";

                // Điều hướng sau đăng nhập
                if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                {
                    return Redirect(model.ReturnUrl);
                }

                if (user.Role != null && (user.Role.RoleName == "Admin" || user.Role.RoleName == "Staff"))
                {
                    return RedirectToAction("Index", "Home", new { area = "Admin" });
                }

                return RedirectToAction("Index", "Home");
            }

            return View(model);
        }

        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var username = model.Username.Trim().ToLower();
                var email = model.Email.Trim().ToLower();
                var phone = model.Phone.Trim();

                // Kiểm tra trùng username
                var usernameExists = await _context.Users.AnyAsync(u => u.Username != null && u.Username.ToLower() == username);
                if (usernameExists)
                {
                    ModelState.AddModelError("Username", "Tên đăng nhập này đã được sử dụng. Vui lòng chọn tên khác.");
                    return View(model);
                }

                var emailExists = await _context.Users.AnyAsync(u => u.Email != null && u.Email.ToLower() == email);
                if (emailExists)
                {
                    ModelState.AddModelError("Email", "Địa chỉ Email này đã được đăng ký tài khoản.");
                    return View(model);
                }

                var phoneExists = await _context.Users.AnyAsync(u => u.Phone == phone);
                if (phoneExists)
                {
                    ModelState.AddModelError("Phone", "Số điện thoại này đã được đăng ký tài khoản.");
                    return View(model);
                }

                var newUser = new User
                {
                    Username = username,
                    FullName = model.FullName.Trim(),
                    Email = email,
                    Phone = phone,
                    PasswordHash = SecurityHelper.HashMD5(model.Password),
                    RoleID = 3, // Khách hàng
                    CreatedAt = DateTime.Now
                };

                _context.Users.Add(newUser);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Đăng ký tài khoản thành công! Vui lòng đăng nhập.";
                return RedirectToAction(nameof(Login));
            }

            return View(model);
        }

        // GET: /Account/Logout
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["Success"] = "Bạn đã đăng xuất khỏi hệ thống.";
            return RedirectToAction("Index", "Home");
        }

        // GET: /Account/AccessDenied
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        // GET: /Account/Profile
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userIdStr, out int userId))
            {
                var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserID == userId);
                if (user != null)
                {
                    // Lấy danh sách đơn hàng thực tế của người dùng từ CSDL kèm chi tiết sản phẩm
                    var orders = await _context.Orders
                        .Include(o => o.OrderItems)
                            .ThenInclude(oi => oi.Product)
                        .Where(o => o.UserID == userId)
                        .OrderByDescending(o => o.OrderDate)
                        .ToListAsync();

                    // Lấy danh sách Voucher thực tế của người dùng từ CSDL
                    var userVouchers = await _context.UserVouchers
                        .Include(uv => uv.Voucher)
                        .Where(uv => uv.UserID == userId && uv.Quantity > 0 && uv.Voucher != null && uv.Voucher.IsActive)
                        .OrderByDescending(uv => uv.ClaimedAt)
                        .ToListAsync();

                    // Lấy danh sách Thông báo thực tế của người dùng từ CSDL
                    var notifications = await _context.Notifications
                        .Where(n => n.UserID == userId)
                        .OrderByDescending(n => n.CreatedAt)
                        .Take(20)
                        .ToListAsync();

                    // Lấy danh sách Sổ địa chỉ nhận hàng của người dùng từ CSDL
                    var addresses = await _context.UserAddresses
                        .Where(a => a.UserID == userId)
                        .OrderByDescending(a => a.IsDefault)
                        .ThenByDescending(a => a.AddressID)
                        .ToListAsync();

                    ViewBag.Orders = orders;
                    ViewBag.UserVouchers = userVouchers;
                    ViewBag.Notifications = notifications;
                    ViewBag.Addresses = addresses;
                    ViewBag.AvatarUrl = AvatarHelper.GetAvatarUrl(_env, userId);
                    return View(user);
                }
            }
            return RedirectToAction(nameof(Login));
        }

        private async Task RefreshUserClaimsAsync(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim("Username", user.Username ?? ""),
                new Claim(ClaimTypes.Email, user.Email ?? ""),
                new Claim(ClaimTypes.MobilePhone, user.Phone ?? ""),
                new Claim(ClaimTypes.Role, user.Role?.RoleName ?? "Customer")
            };

            var authResult = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            var props = authResult?.Properties ?? new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)),
                props);
        }

        // POST: /Account/UpdateProfile
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(string fullName, string? phone, string? email, IFormFile? avatarFile, bool removeAvatar = false)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId))
                return RedirectToAction(nameof(Login));

            var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserID == userId);
            if (user == null)
                return RedirectToAction(nameof(Login));

            if (string.IsNullOrWhiteSpace(fullName))
            {
                TempData["Error"] = "Họ và tên không được để trống.";
                return Redirect("/Account/Profile?tab=profile");
            }

            var cleanEmail = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
            if (!string.IsNullOrEmpty(cleanEmail))
            {
                bool emailUsed = await _context.Users.AnyAsync(u => u.UserID != userId && u.Email != null && u.Email.ToLower() == cleanEmail.ToLower());
                if (emailUsed)
                {
                    TempData["Error"] = "Email này đã được tài khoản khác sử dụng.";
                    return Redirect("/Account/Profile?tab=profile");
                }
            }

            if (removeAvatar)
            {
                AvatarHelper.DeleteAvatar(_env, userId);
            }
            else if (avatarFile != null && avatarFile.Length > 0)
            {
                var saveRes = await AvatarHelper.SaveAvatarAsync(_env, userId, avatarFile);
                if (!saveRes.Success)
                {
                    TempData["Error"] = saveRes.ErrorMessage ?? "Không thể tải ảnh đại diện lên.";
                    return Redirect("/Account/Profile?tab=profile");
                }
            }

            user.FullName = fullName.Trim();
            user.Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
            user.Email = cleanEmail;
            await _context.SaveChangesAsync();
            await RefreshUserClaimsAsync(user);

            TempData["Success"] = "Cập nhật hồ sơ cá nhân và ảnh đại diện thành công!";
            return Redirect("/Account/Profile?tab=profile");
        }

        // POST: /Account/ChangePassword
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(string currentPassword, string newPassword, string confirmPassword)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId))
                return RedirectToAction(nameof(Login));

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return RedirectToAction(nameof(Login));

            if (string.IsNullOrEmpty(currentPassword) || string.IsNullOrEmpty(newPassword))
            {
                TempData["Error"] = "Vui lòng nhập đầy đủ mật khẩu hiện tại và mật khẩu mới.";
                return Redirect("/Account/Profile?tab=password");
            }

            var currentHash = SecurityHelper.HashMD5(currentPassword);
            if (user.PasswordHash != currentHash && user.PasswordHash != currentPassword)
            {
                TempData["Error"] = "Mật khẩu hiện tại không chính xác.";
                return Redirect("/Account/Profile?tab=password");
            }

            if (newPassword.Length < 6)
            {
                TempData["Error"] = "Mật khẩu mới phải có tối thiểu 6 ký tự.";
                return Redirect("/Account/Profile?tab=password");
            }

            if (newPassword != confirmPassword)
            {
                TempData["Error"] = "Xác nhận mật khẩu mới không khớp.";
                return Redirect("/Account/Profile?tab=password");
            }

            user.PasswordHash = SecurityHelper.HashMD5(newPassword);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Đổi mật khẩu thành công!";
            return Redirect("/Account/Profile?tab=password");
        }

        // POST: /Account/AddAddress
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddAddress([FromBody] UserAddress model)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId) || userId <= 0)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập để thực hiện thao tác này!" });
            }

            if (string.IsNullOrWhiteSpace(model.ReceiverName) || string.IsNullOrWhiteSpace(model.ReceiverPhone) || string.IsNullOrWhiteSpace(model.AddressDetail))
            {
                return Json(new { success = false, message = "Vui lòng điền đầy đủ họ tên, số điện thoại và địa chỉ chi tiết!" });
            }

            model.UserID = userId;
            var hasAddresses = await _context.UserAddresses.AnyAsync(a => a.UserID == userId);
            if (!hasAddresses || model.IsDefault)
            {
                model.IsDefault = true;
                var existing = await _context.UserAddresses.Where(a => a.UserID == userId).ToListAsync();
                foreach (var addr in existing) addr.IsDefault = false;
            }

            _context.UserAddresses.Add(model);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Thêm địa chỉ nhận hàng thành công!", addressId = model.AddressID });
        }

        // POST: /Account/UpdateAddress
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> UpdateAddress([FromBody] UserAddress model)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId) || userId <= 0)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập để thực hiện thao tác này!" });
            }

            var addr = await _context.UserAddresses.FirstOrDefaultAsync(a => a.AddressID == model.AddressID && a.UserID == userId);
            if (addr == null)
            {
                return Json(new { success = false, message = "Không tìm thấy địa chỉ này trong sổ địa chỉ!" });
            }

            if (string.IsNullOrWhiteSpace(model.ReceiverName) || string.IsNullOrWhiteSpace(model.ReceiverPhone) || string.IsNullOrWhiteSpace(model.AddressDetail))
            {
                return Json(new { success = false, message = "Vui lòng điền đầy đủ họ tên, số điện thoại và địa chỉ chi tiết!" });
            }

            addr.ReceiverName = model.ReceiverName.Trim();
            addr.ReceiverPhone = model.ReceiverPhone.Trim();
            addr.AddressDetail = model.AddressDetail.Trim();

            if (model.IsDefault && !addr.IsDefault)
            {
                var existing = await _context.UserAddresses.Where(a => a.UserID == userId && a.AddressID != model.AddressID).ToListAsync();
                foreach (var a in existing) a.IsDefault = false;
                addr.IsDefault = true;
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Cập nhật địa chỉ nhận hàng thành công!" });
        }

        // POST: /Account/SetDefaultAddress
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> SetDefaultAddress([FromBody] SetDefaultAddressRequest request)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId) || userId <= 0)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập để thực hiện thao tác này!" });
            }

            var addresses = await _context.UserAddresses.Where(a => a.UserID == userId).ToListAsync();
            var target = addresses.FirstOrDefault(a => a.AddressID == request.AddressId);
            if (target == null)
            {
                return Json(new { success = false, message = "Không tìm thấy địa chỉ!" });
            }

            foreach (var a in addresses)
            {
                a.IsDefault = (a.AddressID == request.AddressId);
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Đã đặt làm địa chỉ nhận hàng mặc định thành công!" });
        }

        // POST: /Account/DeleteAddress
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> DeleteAddress([FromBody] DeleteAddressRequest request)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId) || userId <= 0)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập để thực hiện thao tác này!" });
            }

            var addr = await _context.UserAddresses.FirstOrDefaultAsync(a => a.AddressID == request.AddressId && a.UserID == userId);
            if (addr == null)
            {
                return Json(new { success = false, message = "Không tìm thấy địa chỉ để xóa!" });
            }

            bool wasDefault = addr.IsDefault;
            _context.UserAddresses.Remove(addr);
            await _context.SaveChangesAsync();

            if (wasDefault)
            {
                var next = await _context.UserAddresses.FirstOrDefaultAsync(a => a.UserID == userId);
                if (next != null)
                {
                    next.IsDefault = true;
                    await _context.SaveChangesAsync();
                }
            }

            return Json(new { success = true, message = "Đã xóa địa chỉ thành công!" });
        }
    }

    public class SetDefaultAddressRequest
    {
        public int AddressId { get; set; }
    }

    public class DeleteAddressRequest
    {
        public int AddressId { get; set; }
    }
}
