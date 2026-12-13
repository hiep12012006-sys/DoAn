using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoAn.Areas.Admin.Models;
using DoAn.Models;
using DoAn.Utilities;

namespace DoAn.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,Staff")]
public class HomeController : Controller
{
    private readonly DataContext _context;
    private readonly IWebHostEnvironment _env;

    public HomeController(DataContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public async Task<IActionResult> Index(int? year, int? fromMonth, int? toMonth)
    {
        var currentYear = DateTime.Now.Year;
        int selectedYear = year ?? currentYear;
        int selectedFromMonth = Math.Clamp(fromMonth ?? 1, 1, 12);
        int selectedToMonth = Math.Clamp(toMonth ?? 12, 1, 12);

        if (selectedFromMonth > selectedToMonth)
        {
            (selectedFromMonth, selectedToMonth) = (selectedToMonth, selectedFromMonth);
        }

        var orderYears = await _context.Orders.Select(o => o.OrderDate.Year).Distinct().ToListAsync();
        var importYears = await _context.PurchaseReceipts.Select(r => r.ReceiptDate.Year).Distinct().ToListAsync();
        var availableYears = orderYears
            .Union(importYears)
            .Append(currentYear)
            .Distinct()
            .OrderByDescending(y => y)
            .ToList();

        var startDate = new DateTime(selectedYear, selectedFromMonth, 1, 0, 0, 0);
        var endDate = new DateTime(selectedYear, selectedToMonth, DateTime.DaysInMonth(selectedYear, selectedToMonth), 23, 59, 59);

        var ordersInRange = await _context.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate)
            .ToListAsync();

        var receiptsInRange = await _context.PurchaseReceipts
            .Where(r => r.ReceiptDate >= startDate && r.ReceiptDate <= endDate)
            .ToListAsync();

        var validOrders = ordersInRange.Where(o => o.Status != "Đã hủy").ToList();

        var monthlyRows = new List<MonthlyFinanceRow>();
        for (int m = selectedFromMonth; m <= selectedToMonth; m++)
        {
            var monthAllOrders = ordersInRange.Where(o => o.OrderDate.Month == m).ToList();
            var monthValidOrders = monthAllOrders.Where(o => o.Status != "Đã hủy").ToList();
            var monthOrdersWithCost = monthValidOrders.Where(o => o.OrderItems.Any()).ToList();
            var monthReceipts = receiptsInRange.Where(r => r.ReceiptDate.Month == m).ToList();

            decimal monthCogs = monthOrdersWithCost
                .SelectMany(o => o.OrderItems)
                .Sum(oi => oi.Quantity * (oi.Product?.ImportPrice ?? 0m));

            monthlyRows.Add(new MonthlyFinanceRow
            {
                Month = m,
                Year = selectedYear,
                OrderCount = monthAllOrders.Count,
                CompletedOrderCount = monthAllOrders.Count(o => o.Status == "Hoàn thành"),
                Revenue = monthValidOrders.Sum(o => o.TotalAmount),
                RevenueWithCost = monthOrdersWithCost.Sum(o => o.TotalAmount),
                CostOfGoods = monthCogs,
                HasCostDetails = monthOrdersWithCost.Any(),
                ImportCost = monthReceipts.Sum(r => r.TotalAmount),
                ImportReceiptCount = monthReceipts.Count
            });
        }

        // Top 5 sản phẩm bán chạy nhất trong giai đoạn lọc
        var topProducts = validOrders
            .SelectMany(o => o.OrderItems)
            .GroupBy(oi => oi.ProductID)
            .Select(g =>
            {
                var first = g.First();
                decimal importPrice = first.Product?.ImportPrice ?? 0m;
                int qty = g.Sum(x => x.Quantity);
                return new TopSellingProductDto
                {
                    ProductID = g.Key,
                    ProductName = first.Product?.ProductName ?? first.ProductName,
                    Unit = first.Product?.Unit ?? "Món",
                    QuantitySold = qty,
                    Revenue = g.Sum(x => x.LineTotal),
                    Cost = qty * importPrice
                };
            })
            .OrderByDescending(x => x.QuantitySold)
            .ThenByDescending(x => x.Revenue)
            .Take(5)
            .ToList();

        var allProducts = await _context.Products.ToListAsync();
        var lowStock = allProducts
            .Where(p => p.StockQuantity <= 50)
            .OrderBy(p => p.StockQuantity)
            .Take(6)
            .ToList();
        if (!lowStock.Any())
        {
            lowStock = allProducts.OrderBy(p => p.StockQuantity).Take(5).ToList();
        }

        var vm = new AdminDashboardViewModel
        {
            SelectedYear = selectedYear,
            SelectedFromMonth = selectedFromMonth,
            SelectedToMonth = selectedToMonth,
            AvailableYears = availableYears,

            TotalRevenue = validOrders.Sum(o => o.TotalAmount),
            CompletedRevenue = validOrders.Where(o => o.Status == "Hoàn thành").Sum(o => o.TotalAmount),
            RevenueWithCost = validOrders.Where(o => o.OrderItems.Any()).Sum(o => o.TotalAmount),
            TotalCostOfGoods = validOrders
                .Where(o => o.OrderItems.Any())
                .SelectMany(o => o.OrderItems)
                .Sum(oi => oi.Quantity * (oi.Product?.ImportPrice ?? 0m)),
            OrdersMissingCostCount = validOrders.Count(o => !o.OrderItems.Any()),

            TotalImportCost = receiptsInRange.Sum(r => r.TotalAmount),
            TotalImportReceipts = receiptsInRange.Count,

            TotalOrders = ordersInRange.Count,
            CompletedOrders = ordersInRange.Count(o => o.Status == "Hoàn thành"),
            ProcessingOrders = ordersInRange.Count(o => o.Status != "Hoàn thành" && o.Status != "Đã hủy"),
            CancelledOrders = ordersInRange.Count(o => o.Status == "Đã hủy"),

            TotalProducts = allProducts.Count,
            TotalCustomers = await _context.Users.CountAsync(u => u.Role != null && u.Role.RoleName == "Customer"),
            TotalInventoryValue = allProducts.Sum(p => p.StockQuantity * p.ImportPrice),

            MonthlyRows = monthlyRows,
            TopProducts = topProducts,
            LowStockProducts = lowStock,
            RecentOrders = await _context.Orders.OrderByDescending(o => o.OrderDate).Take(5).ToListAsync()
        };

        return View(vm);
    }

    private async Task<User?> GetCurrentAdminUserAsync()
    {
        int userId = AvatarHelper.GetCurrentUserId(User);
        if (userId > 0)
        {
            var byId = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserID == userId);
            if (byId != null) return byId;
        }

        var usernameClaim = User.FindFirstValue("Username");
        var identityName = User.Identity?.Name;
        return await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u =>
            (!string.IsNullOrEmpty(usernameClaim) && u.Username == usernameClaim) ||
            (!string.IsNullOrEmpty(identityName) && (u.Username == identityName || u.Email == identityName || u.FullName == identityName)));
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
            new Claim(ClaimTypes.Role, user.Role?.RoleName ?? "Admin")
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

    public async Task<IActionResult> Profile()
    {
        var user = await GetCurrentAdminUserAsync();
        ViewBag.CurrentUser = user;
        ViewBag.AvatarUrl = user != null ? AvatarHelper.GetAvatarUrl(_env, user.UserID) : null;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProfile(string fullName, string? phone, string? email, IFormFile? avatarFile, bool removeAvatar = false)
    {
        TempData["ProfileTab"] = "edit";
        var user = await GetCurrentAdminUserAsync();
        if (user == null)
        {
            TempData["Error"] = "Không tìm thấy thông tin tài khoản hiện tại.";
            return RedirectToAction(nameof(Profile));
        }

        if (string.IsNullOrWhiteSpace(fullName))
        {
            TempData["Error"] = "Họ và tên không được để trống.";
            return RedirectToAction(nameof(Profile));
        }

        var cleanEmail = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
        if (!string.IsNullOrEmpty(cleanEmail))
        {
            bool emailUsed = await _context.Users.AnyAsync(u => u.UserID != user.UserID && u.Email != null && u.Email.ToLower() == cleanEmail.ToLower());
            if (emailUsed)
            {
                TempData["Error"] = "Email này đã được sử dụng bởi tài khoản khác.";
                return RedirectToAction(nameof(Profile));
            }
        }

        if (removeAvatar)
        {
            AvatarHelper.DeleteAvatar(_env, user.UserID);
        }
        else if (avatarFile != null && avatarFile.Length > 0)
        {
            var saveRes = await AvatarHelper.SaveAvatarAsync(_env, user.UserID, avatarFile);
            if (!saveRes.Success)
            {
                TempData["Error"] = saveRes.ErrorMessage ?? "Không thể tải ảnh lên.";
                return RedirectToAction(nameof(Profile));
            }
        }

        user.FullName = fullName.Trim();
        user.Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
        user.Email = cleanEmail;
        await _context.SaveChangesAsync();
        await RefreshUserClaimsAsync(user);

        TempData["Success"] = "Cập nhật hồ sơ cá nhân và ảnh đại diện thành công!";
        return RedirectToAction(nameof(Profile));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(string currentPassword, string newPassword, string confirmPassword)
    {
        TempData["ProfileTab"] = "password";
        var user = await GetCurrentAdminUserAsync();
        if (user == null)
        {
            TempData["Error"] = "Không tìm thấy tài khoản.";
            return RedirectToAction(nameof(Profile));
        }

        if (string.IsNullOrEmpty(currentPassword) || string.IsNullOrEmpty(newPassword))
        {
            TempData["Error"] = "Vui lòng nhập đầy đủ mật khẩu hiện tại và mật khẩu mới.";
            return RedirectToAction(nameof(Profile));
        }

        var currentHash = SecurityHelper.HashMD5(currentPassword);
        if (user.PasswordHash != currentHash && user.PasswordHash != currentPassword)
        {
            TempData["Error"] = "Mật khẩu hiện tại không chính xác.";
            return RedirectToAction(nameof(Profile));
        }

        if (newPassword.Length < 6)
        {
            TempData["Error"] = "Mật khẩu mới phải có ít nhất 6 ký tự.";
            return RedirectToAction(nameof(Profile));
        }

        if (newPassword != confirmPassword)
        {
            TempData["Error"] = "Xác nhận mật khẩu mới không khớp.";
            return RedirectToAction(nameof(Profile));
        }

        user.PasswordHash = SecurityHelper.HashMD5(newPassword);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Đổi mật khẩu thành công!";
        return RedirectToAction(nameof(Profile));
    }

    public IActionResult Faq() => View();
    public IActionResult Contact() => View();

    // GET /Admin/Home/MonthDetail?year=2026&month=11
    public async Task<IActionResult> MonthDetail(int year, int month)
    {
        if (month < 1 || month > 12 || year < 2000 || year > 2100)
            return BadRequest("Tháng hoặc năm không hợp lệ.");

        var startDate = new DateTime(year, month, 1, 0, 0, 0);
        var endDate   = new DateTime(year, month, DateTime.DaysInMonth(year, month), 23, 59, 59);

        // --- 1. Phiếu nhập kho trong tháng ---
        var receipts = await _context.PurchaseReceipts
            .Include(r => r.Supplier)
            .Include(r => r.PurchaseReceiptDetails).ThenInclude(d => d.Product)
            .Where(r => r.ReceiptDate >= startDate && r.ReceiptDate <= endDate)
            .OrderBy(r => r.ReceiptDate)
            .ToListAsync();

        // --- 2. Đơn hàng (không tính đã hủy) trong tháng ---
        var orders = await _context.Orders
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
            .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate && o.Status != "Đã hủy")
            .OrderBy(o => o.OrderDate)
            .ToListAsync();

        // --- 3. Tính tồn kho đầu tháng & cuối tháng (tính ngược từ hiện tại) ---
        // Lấy tất cả sản phẩm có biến động trong tháng
        var soldProductIds   = orders.SelectMany(o => o.OrderItems).Select(oi => oi.ProductID).Distinct().ToHashSet();
        var importProductIds = receipts.SelectMany(r => r.PurchaseReceiptDetails).Select(d => d.ProductID).Distinct().ToHashSet();
        var allProductIds    = soldProductIds.Union(importProductIds).ToHashSet();

        var products = await _context.Products
            .Where(p => allProductIds.Contains(p.ProductID))
            .ToListAsync();

        // Tổng bán ra từ HIỆN TẠI đến HẾT THÁNG (để tính tồn cuối tháng từ tồn hiện tại)
        // Thực tế: tồn cuối tháng = tồn hiện tại + (hàng bán sau tháng) - (hàng nhập sau tháng)
        // Nhưng vì DB không lưu snapshot, ta dùng công thức đơn giản nhất:
        //   stockEnd   = currentStock + quantitySoldAfter - quantityImportedAfter
        //   stockBegin = stockEnd + quantitySoldInMonth - quantityImportedInMonth

        // Hàng bán sau tháng (không tính đã hủy) — join query
        var allProductIdsList = allProductIds.ToList();
        var soldAfterRaw = await (
            from oi in _context.OrderItems
            join o in _context.Orders on oi.OrderID equals o.OrderID
            where o.OrderDate > endDate && o.Status != "Đã hủy" && allProductIdsList.Contains(oi.ProductID)
            group oi by oi.ProductID into g
            select new { ProductID = g.Key, Qty = g.Sum(x => x.Quantity) }
        ).ToListAsync();
        var soldAfterMap = soldAfterRaw.ToDictionary(x => x.ProductID, x => x.Qty);

        // Hàng nhập sau tháng (join query để tránh Include + GroupBy không tương thích)
        var importedAfterRaw = await (
            from d in _context.PurchaseReceiptDetails
            join r in _context.PurchaseReceipts on d.PurchaseReceiptID equals r.PurchaseReceiptID
            where r.ReceiptDate > endDate && allProductIdsList.Contains(d.ProductID)
            group d by d.ProductID into g
            select new { ProductID = g.Key, Qty = g.Sum(x => x.Quantity) }
        ).ToListAsync();
        var importedAfterMap = importedAfterRaw.ToDictionary(x => x.ProductID, x => x.Qty);

        // Hàng bán trong tháng
        var soldInMonthMap = orders
            .SelectMany(o => o.OrderItems)
            .GroupBy(oi => oi.ProductID)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));

        // Hàng nhập trong tháng
        var importedInMonthMap = receipts
            .SelectMany(r => r.PurchaseReceiptDetails)
            .GroupBy(d => d.ProductID)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));

        var stockRows = products.Select(p =>
        {
            int soldAfter     = soldAfterMap.GetValueOrDefault(p.ProductID, 0);
            int importedAfter = importedAfterMap.GetValueOrDefault(p.ProductID, 0);
            int soldInMonth   = soldInMonthMap.GetValueOrDefault(p.ProductID, 0);
            int importedInMonth = importedInMonthMap.GetValueOrDefault(p.ProductID, 0);

            int stockEnd   = p.StockQuantity + soldAfter - importedAfter;
            int stockBegin = stockEnd + soldInMonth - importedInMonth;
            return new MonthStockRow
            {
                ProductID      = p.ProductID,
                ProductName    = p.ProductName,
                Unit           = p.Unit ?? "Món",
                StockBegin     = Math.Max(0, stockBegin),
                ImportedInMonth = importedInMonth,
                SoldInMonth    = soldInMonth,
                StockEnd       = Math.Max(0, stockEnd),
                ImportPrice    = p.ImportPrice
            };
        }).OrderBy(x => x.ProductName).ToList();

        var vm = new MonthDetailViewModel
        {
            Year     = year,
            Month    = month,
            Receipts = receipts,
            Orders   = orders,
            StockRows = stockRows
        };

        return PartialView("_MonthDetail", vm);
    }

    [AllowAnonymous]
    public IActionResult Error404() => View();
}
