using System;
using System.Collections.Generic;
using DoAn.Models;

namespace DoAn.Areas.Admin.Models
{
    // ═══════════════════════════════════════════════════════════════
    //  SECTION 1 — DOANH THU & ĐƠN HÀNG
    // ═══════════════════════════════════════════════════════════════
    public class DailyRevenueDto
    {
        public int    Day       { get; set; }
        public DateTime Date    { get; set; }
        public decimal Revenue  { get; set; }
        public int    OrderCount{ get; set; }
    }

    public class CategoryRevenueDto
    {
        public string CategoryName { get; set; } = string.Empty;
        public decimal Revenue     { get; set; }
        public int    QuantitySold { get; set; }
        public decimal Pct         { get; set; }   // % tổng doanh thu
    }

    // ═══════════════════════════════════════════════════════════════
    //  SECTION 2 — CHI PHÍ & LỢI NHUẬN
    // ═══════════════════════════════════════════════════════════════
    public class ExpenseSummaryDto
    {
        public string Category    { get; set; } = string.Empty;
        public string CategoryLabel { get; set; } = string.Empty;
        public decimal Amount     { get; set; }
        public List<MonthlyExpense> Items { get; set; } = new();
    }

    // ═══════════════════════════════════════════════════════════════
    //  SECTION 3 — TỒN KHO
    // ═══════════════════════════════════════════════════════════════
    public class StockStatusDto
    {
        public int     ProductID    { get; set; }
        public string  ProductName  { get; set; } = string.Empty;
        public string  CategoryName { get; set; } = string.Empty;
        public string  Unit         { get; set; } = string.Empty;
        public int     Stock        { get; set; }
        public decimal ImportPrice  { get; set; }
        public decimal Price        { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int     SoldThisMonth{ get; set; }
        public decimal InventoryValue => Stock * ImportPrice;
        public decimal Margin        => Price > 0 ? Math.Round((Price - ImportPrice) / Price * 100m, 1) : 0m;
        public bool    IsLowStock    => Stock <= 20;
        public bool    IsExpiryWarning => ExpiryDate.HasValue && ExpiryDate.Value <= DateTime.Today.AddDays(30);
        public bool    IsExpired      => ExpiryDate.HasValue && ExpiryDate.Value < DateTime.Today;
        public int     DaysUntilExpiry => ExpiryDate.HasValue
            ? (int)(ExpiryDate.Value - DateTime.Today).TotalDays : int.MaxValue;
    }

    // ═══════════════════════════════════════════════════════════════
    //  SECTION 4 — HIỆU QUẢ TỪNG MẶT HÀNG
    // ═══════════════════════════════════════════════════════════════
    public class ProductPerformanceDto
    {
        public int     ProductID    { get; set; }
        public string  ProductName  { get; set; } = string.Empty;
        public string  CategoryName { get; set; } = string.Empty;
        public string  Unit         { get; set; } = string.Empty;
        public int     QuantitySold { get; set; }
        public decimal Revenue      { get; set; }
        public decimal Cost         { get; set; }
        public decimal GrossProfit  => Revenue - Cost;
        public decimal MarginPct    => Revenue > 0 ? Math.Round(GrossProfit / Revenue * 100m, 1) : 0m;
        public int     DaysWithSales{ get; set; }   // số ngày có phát sinh bán
        public int     Stock        { get; set; }
        public decimal Price        { get; set; }
        public decimal ImportPrice  { get; set; }
    }

    // ═══════════════════════════════════════════════════════════════
    //  SECTION 5 — NHÀ CUNG CẤP & NHẬP HÀNG
    // ═══════════════════════════════════════════════════════════════
    public class SupplierReportDto
    {
        public int     SupplierID   { get; set; }
        public string  SupplierName { get; set; } = string.Empty;
        public string? Phone        { get; set; }
        public int     ReceiptCount { get; set; }
        public decimal TotalAmount  { get; set; }
        public List<PurchaseReceipt> Receipts { get; set; } = new();
    }

    // ═══════════════════════════════════════════════════════════════
    //  MAIN REPORT VIEW MODEL
    // ═══════════════════════════════════════════════════════════════
    public class ReportViewModel
    {
        // Bộ lọc
        public int SelectedYear  { get; set; }
        public int SelectedMonth { get; set; }
        public List<int> AvailableYears  { get; set; } = new();
        public string MonthLabel => $"Tháng {SelectedMonth}/{SelectedYear}";
        public string PrevMonthLabel { get; set; } = string.Empty;

        // ─── SECTION 1: Doanh thu ──────────────────────────────────
        public decimal Revenue          { get; set; }
        public decimal PrevRevenue      { get; set; }
        public decimal RevenueChange    => Revenue - PrevRevenue;
        public decimal RevenueChangePct => PrevRevenue > 0 ? Math.Round(RevenueChange / PrevRevenue * 100m, 1) : 0m;
        public int     OrderCount       { get; set; }
        public int     PrevOrderCount   { get; set; }
        public decimal AvgOrderValue    => OrderCount > 0 ? Math.Round(Revenue / OrderCount, 0) : 0m;
        public DailyRevenueDto? BestDay  { get; set; }
        public DailyRevenueDto? WorstDay { get; set; }
        public List<DailyRevenueDto>     DailyRevenues    { get; set; } = new();
        public List<CategoryRevenueDto>  CategoryRevenues { get; set; } = new();

        // ─── SECTION 2: Chi phí & Lợi nhuận ───────────────────────
        public decimal CostOfGoods      { get; set; }
        public decimal GrossProfit      => Revenue - CostOfGoods;
        public decimal GrossMarginPct   => Revenue > 0 ? Math.Round(GrossProfit / Revenue * 100m, 1) : 0m;
        public decimal TotalFixedExpenses => ExpenseSummaries.Sum(e => e.Amount);
        public decimal NetProfit        => GrossProfit - TotalFixedExpenses;
        public List<ExpenseSummaryDto>   ExpenseSummaries { get; set; } = new();
        public List<MonthlyExpense>      AllExpenses      { get; set; } = new();

        // ─── SECTION 3: Tồn kho ────────────────────────────────────
        public decimal TotalInventoryValue { get; set; }
        public int     TotalProducts       { get; set; }
        public List<StockStatusDto> LowStockProducts    { get; set; } = new();  // ≤ 20
        public List<StockStatusDto> ExpiryWarningProducts{ get; set; } = new(); // ≤ 30 ngày
        public List<StockStatusDto> ExpiredProducts     { get; set; } = new();
        public List<StockStatusDto> SlowMovingProducts  { get; set; } = new();  // bán 0 trong tháng mà tồn nhiều
        public List<StockStatusDto> AllStockStatus      { get; set; } = new();

        // ─── SECTION 4: Hiệu quả từng mặt hàng ────────────────────
        public List<ProductPerformanceDto> TopSellingProducts    { get; set; } = new();  // top 10 bán chạy
        public List<ProductPerformanceDto> SlowProducts          { get; set; } = new();  // 0 bán trong tháng
        public List<ProductPerformanceDto> HighMarginProducts    { get; set; } = new();  // margin > 30%
        public List<ProductPerformanceDto> LowMarginProducts     { get; set; } = new();  // margin < 10%
        public List<ProductPerformanceDto> AllProductPerformance { get; set; } = new();

        // ─── SECTION 5: Nhà cung cấp ───────────────────────────────
        public decimal TotalImportCost   { get; set; }
        public int     TotalImportReceipts{ get; set; }
        public List<SupplierReportDto> SupplierReports { get; set; } = new();

        // ─── SECTION 6: Tóm tắt & Gợi ý ───────────────────────────
        // Tính từ dữ liệu trên
        public List<string> Suggestions { get; set; } = new();
    }
}
