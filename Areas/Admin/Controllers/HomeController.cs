using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoAn.Models;

namespace DoAn.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,Staff")]
public class HomeController : Controller
{
    private readonly DataContext _context;

    public HomeController(DataContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? year, int? fromMonth, int? toMonth)
    {
        var currentYear = DateTime.Now.Year;
        var currentMonth = DateTime.Now.Month;

        int selectedYear = year ?? currentYear;
        int selectedFromMonth = fromMonth ?? 1;
        int selectedToMonth = toMonth ?? 12;

        if (selectedFromMonth > selectedToMonth)
        {
            var temp = selectedFromMonth;
            selectedFromMonth = selectedToMonth;
            selectedToMonth = temp;
        }

        // Lấy danh sách các năm có đơn hàng
        var availableYears = await _context.Orders
            .Select(o => o.OrderDate.Year)
            .Distinct()
            .OrderByDescending(y => y)
            .ToListAsync();

        if (!availableYears.Contains(currentYear))
        {
            availableYears.Insert(0, currentYear);
        }

        // Ngày bắt đầu và ngày kết thúc
        var startDate = new DateTime(selectedYear, selectedFromMonth, 1, 0, 0, 0);
        var daysInEndMonth = DateTime.DaysInMonth(selectedYear, selectedToMonth);
        var endDate = new DateTime(selectedYear, selectedToMonth, daysInEndMonth, 23, 59, 59);

        var ordersInRange = await _context.Orders
            .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate)
            .ToListAsync();

        var monthlyLabels = new List<string>();
        var monthlyRevenues = new List<decimal>();
        var monthlyOrderCounts = new List<int>();

        for (int m = selectedFromMonth; m <= selectedToMonth; m++)
        {
            monthlyLabels.Add($"T{m}/{selectedYear}");
            var ordersInMonth = ordersInRange.Where(o => o.OrderDate.Month == m).ToList();
            var rev = ordersInMonth.Where(o => o.Status != "Đã hủy").Sum(o => o.TotalAmount);
            var count = ordersInMonth.Count;

            monthlyRevenues.Add(rev);
            monthlyOrderCounts.Add(count);
        }

        ViewBag.SelectedYear = selectedYear;
        ViewBag.SelectedFromMonth = selectedFromMonth;
        ViewBag.SelectedToMonth = selectedToMonth;
        ViewBag.AvailableYears = availableYears;

        ViewBag.TotalRevenue = ordersInRange.Where(o => o.Status != "Đã hủy").Sum(o => o.TotalAmount);
        ViewBag.TotalOrders = ordersInRange.Count;
        ViewBag.CompletedOrders = ordersInRange.Count(o => o.Status == "Hoàn thành");
        ViewBag.ProcessingOrders = ordersInRange.Count(o => o.Status == "Đang xử lý (Mới)" || o.Status == "Đang giao hàng");
        ViewBag.CancelledOrders = ordersInRange.Count(o => o.Status == "Đã hủy");

        ViewBag.MonthlyLabels = monthlyLabels;
        ViewBag.MonthlyRevenues = monthlyRevenues;
        ViewBag.MonthlyOrderCounts = monthlyOrderCounts;

        ViewBag.TotalProducts = await _context.Products.CountAsync();
        ViewBag.TotalCustomers = await _context.Users.CountAsync(u => u.Role != null && u.Role.RoleName == "Customer");

        // 5 đơn hàng mới nhất
        ViewBag.RecentOrders = await _context.Orders
            .OrderByDescending(o => o.OrderDate)
            .Take(5)
            .ToListAsync();

        return View();
    }

    public async Task<IActionResult> Profile()
    {
        var username = User.Identity?.Name;
        var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Username == username || u.Email == username);
        ViewBag.CurrentUser = user;
        return View();
    }

    public IActionResult Faq()
    {
        return View();
    }

    public IActionResult Contact()
    {
        return View();
    }

    public IActionResult Blank()
    {
        return View();
    }

    [AllowAnonymous]
    public IActionResult Error404()
    {
        return View();
    }
}
