using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DoAn.Areas.Admin.Models;
using DoAn.Models;

namespace DoAn.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,Staff")]
public class ReportController : Controller
{
    private readonly DataContext _db;

    public ReportController(DataContext db) => _db = db;

    // ─── Helper: label cho category chi phí ─────────────────────────────────
    private static string ExpenseCategoryLabel(string cat) => cat switch
    {
        "Rent"      => "Thuê mặt bằng",
        "Utilities" => "Điện / Nước / Internet",
        "Salary"    => "Lương nhân viên",
        "Shipping"  => "Chi phí vận chuyển",
        "Damage"    => "Hao hụt / Hư hỏng",
        "Other"     => "Chi phí khác",
        _           => cat
    };

    // ════════════════════════════════════════════════════════════════════════
    //  GET /Admin/Report
    // ════════════════════════════════════════════════════════════════════════
    public async Task<IActionResult> Index(int? year, int? month)
    {
        var now          = DateTime.Now;
        int selYear      = year  ?? now.Year;
        int selMonth     = month ?? now.Month;
        if (selMonth < 1 || selMonth > 12) selMonth = now.Month;

        // Khoảng thời gian tháng hiện tại
        var startDate = new DateTime(selYear, selMonth, 1, 0, 0, 0);
        var endDate   = new DateTime(selYear, selMonth, DateTime.DaysInMonth(selYear, selMonth), 23, 59, 59);

        // Tháng trước
        var prevStart = startDate.AddMonths(-1);
        var prevEnd   = new DateTime(prevStart.Year, prevStart.Month,
                            DateTime.DaysInMonth(prevStart.Year, prevStart.Month), 23, 59, 59);

        // ─── Năm có sẵn ─────────────────────────────────────────────────────
        var orderYears  = await _db.Orders.Select(o => o.OrderDate.Year).Distinct().ToListAsync();
        var importYears = await _db.PurchaseReceipts.Select(r => r.ReceiptDate.Year).Distinct().ToListAsync();
        var availYears  = orderYears.Union(importYears).Append(now.Year)
                            .Distinct().OrderByDescending(y => y).ToList();

        // ─── Tải dữ liệu đơn hàng (tháng này + tháng trước) ─────────────────
        var ordersThisMonth = await _db.Orders
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Product).ThenInclude(p => p!.Category)
            .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate && o.Status != "Đã hủy")
            .ToListAsync();

        var ordersPrevMonth = await _db.Orders
            .Where(o => o.OrderDate >= prevStart && o.OrderDate <= prevEnd && o.Status != "Đã hủy")
            .ToListAsync();

        // ─── Phiếu nhập kho tháng này ────────────────────────────────────────
        var receipts = await _db.PurchaseReceipts
            .Include(r => r.Supplier)
            .Include(r => r.PurchaseReceiptDetails).ThenInclude(d => d.Product)
            .Where(r => r.ReceiptDate >= startDate && r.ReceiptDate <= endDate)
            .OrderBy(r => r.ReceiptDate)
            .ToListAsync();

        // ─── Tất cả sản phẩm (kèm danh mục) ─────────────────────────────────
        var allProducts = await _db.Products
            .Include(p => p.Category)
            .ToListAsync();

        // ─── Chi phí tháng này ───────────────────────────────────────────────
        var expenses = await _db.MonthlyExpenses
            .Where(e => e.Year == selYear && e.Month == selMonth)
            .OrderBy(e => e.Category).ThenBy(e => e.ExpenseName)
            .ToListAsync();

        // ════════════════════════════════════════════════════════════════════
        //  SECTION 1: Doanh thu
        // ════════════════════════════════════════════════════════════════════
        decimal revenue     = ordersThisMonth.Sum(o => o.TotalAmount);
        decimal prevRevenue = ordersPrevMonth.Sum(o => o.TotalAmount);

        // Doanh thu từng ngày
        var daysInMonth  = DateTime.DaysInMonth(selYear, selMonth);
        var dailyLookup  = ordersThisMonth
            .GroupBy(o => o.OrderDate.Day)
            .ToDictionary(g => g.Key, g => (Rev: g.Sum(x => x.TotalAmount), Count: g.Count()));

        var dailyRevenues = Enumerable.Range(1, daysInMonth).Select(d =>
        {
            var dateVal = new DateTime(selYear, selMonth, d);
            dailyLookup.TryGetValue(d, out var info);
            return new DailyRevenueDto
            {
                Day        = d,
                Date       = dateVal,
                Revenue    = info.Rev,
                OrderCount = info.Count
            };
        }).ToList();

        var activeDays = dailyRevenues.Where(d => d.Revenue > 0).ToList();
        var bestDay    = activeDays.OrderByDescending(d => d.Revenue).FirstOrDefault();
        var worstDay   = activeDays.OrderBy(d => d.Revenue).FirstOrDefault();

        // Doanh thu theo danh mục
        var allOrderItems = ordersThisMonth.SelectMany(o => o.OrderItems).ToList();
        var totalRevForPct = revenue > 0 ? revenue : 1m;

        var catRevenues = allOrderItems
            .GroupBy(oi => oi.Product?.Category?.CategoryName ?? "Khác")
            .Select(g => new CategoryRevenueDto
            {
                CategoryName = g.Key,
                Revenue      = g.Sum(x => x.LineTotal),
                QuantitySold = g.Sum(x => x.Quantity),
                Pct          = Math.Round(g.Sum(x => x.LineTotal) / totalRevForPct * 100m, 1)
            })
            .OrderByDescending(c => c.Revenue)
            .ToList();

        // ════════════════════════════════════════════════════════════════════
        //  SECTION 2: Chi phí & Lợi nhuận
        // ════════════════════════════════════════════════════════════════════
        decimal cogs = allOrderItems
            .Sum(oi => oi.Quantity * (oi.Product?.ImportPrice ?? 0m));

        var expenseSummaries = expenses
            .GroupBy(e => e.Category)
            .Select(g => new ExpenseSummaryDto
            {
                Category      = g.Key,
                CategoryLabel = ExpenseCategoryLabel(g.Key),
                Amount        = g.Sum(x => x.Amount),
                Items         = g.ToList()
            })
            .OrderBy(e => e.Category)
            .ToList();

        // ════════════════════════════════════════════════════════════════════
        //  SECTION 3: Tồn kho
        // ════════════════════════════════════════════════════════════════════
        // Số lượng bán trong tháng mỗi SP
        var soldMap = allOrderItems
            .GroupBy(oi => oi.ProductID)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));

        var allStock = allProducts.Select(p => new StockStatusDto
        {
            ProductID    = p.ProductID,
            ProductName  = p.ProductName,
            CategoryName = p.Category?.CategoryName ?? "—",
            Unit         = p.Unit ?? "Món",
            Stock        = p.StockQuantity,
            ImportPrice  = p.ImportPrice,
            Price        = p.Price,
            ExpiryDate   = p.ExpiryDate,
            SoldThisMonth = soldMap.GetValueOrDefault(p.ProductID, 0)
        }).OrderBy(x => x.ProductName).ToList();

        // ════════════════════════════════════════════════════════════════════
        //  SECTION 4: Hiệu quả từng mặt hàng
        // ════════════════════════════════════════════════════════════════════
        // Số ngày phát sinh bán
        var daysSoldMap = allOrderItems
            .GroupBy(oi => oi.ProductID)
            .ToDictionary(g => g.Key,
                g => g.Select(x => x.Order?.OrderDate.Day ?? 0).Distinct().Count());

        var productPerf = allProducts.Select(p =>
        {
            var rev  = allOrderItems.Where(oi => oi.ProductID == p.ProductID).Sum(oi => oi.LineTotal);
            var qty  = soldMap.GetValueOrDefault(p.ProductID, 0);
            var cost = qty * p.ImportPrice;
            return new ProductPerformanceDto
            {
                ProductID    = p.ProductID,
                ProductName  = p.ProductName,
                CategoryName = p.Category?.CategoryName ?? "—",
                Unit         = p.Unit ?? "Món",
                QuantitySold = qty,
                Revenue      = rev,
                Cost         = cost,
                DaysWithSales = daysSoldMap.GetValueOrDefault(p.ProductID, 0),
                Stock        = p.StockQuantity,
                Price        = p.Price,
                ImportPrice  = p.ImportPrice
            };
        }).ToList();

        // ════════════════════════════════════════════════════════════════════
        //  SECTION 5: Nhà cung cấp
        // ════════════════════════════════════════════════════════════════════
        var supplierReports = receipts
            .GroupBy(r => r.SupplierID)
            .Select(g =>
            {
                var first = g.First();
                return new SupplierReportDto
                {
                    SupplierID   = g.Key,
                    SupplierName = first.Supplier?.SupplierName ?? $"NCC #{g.Key}",
                    Phone        = first.Supplier?.Phone,
                    ReceiptCount = g.Count(),
                    TotalAmount  = g.Sum(r => r.TotalAmount),
                    Receipts     = g.OrderBy(r => r.ReceiptDate).ToList()
                };
            })
            .OrderByDescending(s => s.TotalAmount)
            .ToList();

        // ════════════════════════════════════════════════════════════════════
        //  SECTION 6: Gợi ý tự động
        // ════════════════════════════════════════════════════════════════════
        var suggestions = new List<string>();
        var vm = new ReportViewModel
        {
            SelectedYear   = selYear,
            SelectedMonth  = selMonth,
            AvailableYears = availYears,
            PrevMonthLabel = $"Tháng {prevStart.Month}/{prevStart.Year}",

            // Section 1
            Revenue         = revenue,
            PrevRevenue     = prevRevenue,
            OrderCount      = ordersThisMonth.Count,
            PrevOrderCount  = ordersPrevMonth.Count,
            BestDay         = bestDay,
            WorstDay        = worstDay,
            DailyRevenues   = dailyRevenues,
            CategoryRevenues= catRevenues,

            // Section 2
            CostOfGoods      = cogs,
            ExpenseSummaries = expenseSummaries,
            AllExpenses      = expenses,

            // Section 3
            TotalInventoryValue  = allProducts.Sum(p => p.StockQuantity * p.ImportPrice),
            TotalProducts        = allProducts.Count,
            AllStockStatus       = allStock,
            LowStockProducts     = allStock.Where(s => s.IsLowStock && !s.IsExpired).OrderBy(s => s.Stock).Take(10).ToList(),
            ExpiryWarningProducts= allStock.Where(s => s.IsExpiryWarning && !s.IsExpired).OrderBy(s => s.DaysUntilExpiry).ToList(),
            ExpiredProducts      = allStock.Where(s => s.IsExpired).OrderBy(s => s.ExpiryDate).ToList(),
            SlowMovingProducts   = allStock.Where(s => s.SoldThisMonth == 0 && s.Stock > 50)
                                           .OrderByDescending(s => s.Stock).Take(10).ToList(),

            // Section 4
            AllProductPerformance= productPerf.OrderByDescending(p => p.QuantitySold).ToList(),
            TopSellingProducts   = productPerf.Where(p => p.QuantitySold > 0).OrderByDescending(p => p.QuantitySold).Take(10).ToList(),
            SlowProducts         = productPerf.Where(p => p.QuantitySold == 0).OrderByDescending(p => p.Stock).Take(10).ToList(),
            HighMarginProducts   = productPerf.Where(p => p.MarginPct > 30 && p.QuantitySold > 0).OrderByDescending(p => p.MarginPct).Take(10).ToList(),
            LowMarginProducts    = productPerf.Where(p => p.Revenue > 0 && p.MarginPct < 10).OrderBy(p => p.MarginPct).Take(10).ToList(),

            // Section 5
            TotalImportCost    = receipts.Sum(r => r.TotalAmount),
            TotalImportReceipts= receipts.Count,
            SupplierReports    = supplierReports,

            Suggestions = suggestions
        };

        // Tạo gợi ý tự động
        if (vm.RevenueChange < 0)
            suggestions.Add($"⚠️ Doanh thu giảm {Math.Abs(vm.RevenueChangePct)}% so với {vm.PrevMonthLabel} ({Math.Abs(vm.RevenueChange):N0}₫). Cân nhắc chạy khuyến mãi.");
        else if (vm.RevenueChange > 0)
            suggestions.Add($"✅ Doanh thu tăng {vm.RevenueChangePct}% so với {vm.PrevMonthLabel}. Tiếp tục phát huy!");

        if (vm.LowStockProducts.Any())
            suggestions.Add($"📦 {vm.LowStockProducts.Count} mặt hàng sắp hết kho (≤20 đơn vị) — cần nhập thêm sớm.");
        if (vm.ExpiredProducts.Any())
            suggestions.Add($"🗑️ {vm.ExpiredProducts.Count} mặt hàng đã hết hạn — cần xử lý ngay.");
        if (vm.ExpiryWarningProducts.Any())
            suggestions.Add($"⏰ {vm.ExpiryWarningProducts.Count} mặt hàng sắp hết hạn trong 30 ngày — cân nhắc giảm giá.");
        if (vm.NetProfit < 0 && vm.AllExpenses.Any())
            suggestions.Add($"💸 Lợi nhuận ròng âm ({vm.NetProfit:N0}₫). Kiểm tra lại các khoản chi phí.");
        if (vm.LowMarginProducts.Any())
            suggestions.Add($"📉 {vm.LowMarginProducts.Count} mặt hàng có biên lãi <10% — cân nhắc điều chỉnh giá bán.");
        if (vm.SlowMovingProducts.Any())
            suggestions.Add($"🐢 {vm.SlowMovingProducts.Count} mặt hàng tồn nhiều nhưng không bán được — cần xem xét.");

        return View(vm);
    }

    // ════════════════════════════════════════════════════════════════════════
    //  AJAX: Lấy doanh thu từng ngày (cho biểu đồ drill-down)
    // ════════════════════════════════════════════════════════════════════════
    public async Task<IActionResult> DailyDetail(int year, int month, int day)
    {
        var date  = new DateTime(year, month, day, 0, 0, 0);
        var dend  = date.AddDays(1).AddSeconds(-1);
        var orders = await _db.Orders
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
            .Where(o => o.OrderDate >= date && o.OrderDate <= dend && o.Status != "Đã hủy")
            .OrderBy(o => o.OrderDate)
            .ToListAsync();
        return PartialView("_DailyDetail", orders);
    }

    // ════════════════════════════════════════════════════════════════════════
    //  CRUD chi phí tháng (AJAX inline)
    // ════════════════════════════════════════════════════════════════════════
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddExpense(MonthlyExpense model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
        _db.MonthlyExpenses.Add(model);
        await _db.SaveChangesAsync();
        return Json(new { ok = true, id = model.ExpenseID, amount = model.Amount });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteExpense(int id)
    {
        var e = await _db.MonthlyExpenses.FindAsync(id);
        if (e == null) return NotFound();
        _db.MonthlyExpenses.Remove(e);
        await _db.SaveChangesAsync();
        return Json(new { ok = true });
    }

    // ════════════════════════════════════════════════════════════════════════
    //  XUẤT BÁO CÁO EXCEL (CSV UTF-8 BOM)
    // ════════════════════════════════════════════════════════════════════════
    public async Task<IActionResult> ExportExcel(int? year, int? month)
    {
        var now = DateTime.Now;
        int selYear = year ?? now.Year;
        int selMonth = month ?? now.Month;
        if (selMonth < 1 || selMonth > 12) selMonth = now.Month;

        var startDate = new DateTime(selYear, selMonth, 1, 0, 0, 0);
        var endDate = new DateTime(selYear, selMonth, DateTime.DaysInMonth(selYear, selMonth), 23, 59, 59);

        var orders = await _db.Orders
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
            .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate && o.Status != "Đã hủy")
            .ToListAsync();

        var expenses = await _db.MonthlyExpenses
            .Where(e => e.Year == selYear && e.Month == selMonth)
            .ToListAsync();

        var receipts = await _db.PurchaseReceipts
            .Where(r => r.ReceiptDate >= startDate && r.ReceiptDate <= endDate)
            .ToListAsync();

        decimal revenue = orders.Sum(o => o.TotalAmount);
        decimal cogs = orders.SelectMany(o => o.OrderItems).Sum(oi => oi.Quantity * (oi.Product?.ImportPrice ?? 0m));
        decimal grossProfit = revenue - cogs;
        decimal fixedExp = expenses.Sum(e => e.Amount);
        decimal netProfit = grossProfit - fixedExp;
        decimal importCost = receipts.Sum(r => r.TotalAmount);

        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"BAO CAO KINH DOANH THANG {selMonth}/{selYear}");
        sb.AppendLine($"Tong so don hang,{orders.Count}");
        sb.AppendLine($"Tong doanh thu,{revenue:0}");
        sb.AppendLine($"Gia von hang ban,{cogs:0}");
        sb.AppendLine($"Loi nhuan gop,{grossProfit:0}");
        sb.AppendLine($"Chi phi co dinh,{fixedExp:0}");
        sb.AppendLine($"Loi nhuan rong,{netProfit:0}");
        sb.AppendLine($"Tien nhap kho,{importCost:0}");
        sb.AppendLine();

        sb.AppendLine("CHI TIET SAN PHAM BAN TRONG THANG");
        sb.AppendLine("San pham,So luong ban,Doanh thu,Gia von,Lai gop");
        var prodRows = orders.SelectMany(o => o.OrderItems)
            .GroupBy(oi => oi.ProductID)
            .Select(g =>
            {
                var first = g.First();
                var name = (first.Product?.ProductName ?? first.ProductName).Replace("\"", "\"\"");
                int qty = g.Sum(x => x.Quantity);
                decimal rev = g.Sum(x => x.LineTotal);
                decimal cost = qty * (first.Product?.ImportPrice ?? 0m);
                return $"\"{name}\",{qty},{rev:0},{cost:0},{(rev - cost):0}";
            });
        foreach (var line in prodRows) sb.AppendLine(line);

        var preamble = System.Text.Encoding.UTF8.GetPreamble();
        var body = System.Text.Encoding.UTF8.GetBytes(sb.ToString());
        var bytes = preamble.Concat(body).ToArray();
        return File(bytes, "text/csv; charset=utf-8", $"BaoCao_T{selMonth}_{selYear}.csv");
    }
}
