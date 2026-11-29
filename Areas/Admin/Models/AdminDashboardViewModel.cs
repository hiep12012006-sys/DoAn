using System;
using System.Collections.Generic;
using DoAn.Models;

namespace DoAn.Areas.Admin.Models
{
    public class MonthlyFinanceRow
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public string Label => $"T{Month}/{Year}";
        public int OrderCount { get; set; }
        public int CompletedOrderCount { get; set; }
        public decimal Revenue { get; set; }
        public decimal RevenueWithCost { get; set; }
        public decimal CostOfGoods { get; set; }
        public decimal GrossProfit => RevenueWithCost - CostOfGoods;
        public decimal ProfitMarginPct => RevenueWithCost > 0 ? Math.Round(GrossProfit / RevenueWithCost * 100m, 1) : 0m;
        public decimal ImportCost { get; set; }
        public int ImportReceiptCount { get; set; }
        public decimal NetCashFlow => Revenue - ImportCost;
        public bool HasCostDetails { get; set; }
    }

    public class TopSellingProductDto
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public int QuantitySold { get; set; }
        public decimal Revenue { get; set; }
        public decimal Cost { get; set; }
        public decimal Profit => Revenue - Cost;
    }

    public class AdminDashboardViewModel
    {
        public int SelectedYear { get; set; }
        public int SelectedFromMonth { get; set; }
        public int SelectedToMonth { get; set; }
        public List<int> AvailableYears { get; set; } = new();

        // KPI tổng quan trong khoảng lọc
        public decimal TotalRevenue { get; set; }
        public decimal CompletedRevenue { get; set; }
        public decimal TotalCostOfGoods { get; set; }
        public decimal RevenueWithCost { get; set; }
        public decimal TotalGrossProfit => RevenueWithCost - TotalCostOfGoods;
        public decimal GrossMarginPct => RevenueWithCost > 0 ? Math.Round(TotalGrossProfit / RevenueWithCost * 100m, 1) : 0m;
        public decimal TotalImportCost { get; set; }
        public int TotalImportReceipts { get; set; }
        public decimal NetCashFlow => TotalRevenue - TotalImportCost;
        public int OrdersMissingCostCount { get; set; }

        // Trạng thái đơn hàng
        public int TotalOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int ProcessingOrders { get; set; }
        public int CancelledOrders { get; set; }

        // Cửa hàng & tồn kho hiện tại
        public int TotalProducts { get; set; }
        public int TotalCustomers { get; set; }
        public decimal TotalInventoryValue { get; set; }

        // Bảng chi tiết từng tháng & dữ liệu biểu đồ
        public List<MonthlyFinanceRow> MonthlyRows { get; set; } = new();

        // Bảng phụ vận hành
        public List<TopSellingProductDto> TopProducts { get; set; } = new();
        public List<Products> LowStockProducts { get; set; } = new();
        public List<Order> RecentOrders { get; set; } = new();
    }

    // ─── Drill-down chi tiết tháng ───────────────────────────────────────────

    public class MonthStockRow
    {
        public int     ProductID       { get; set; }
        public string  ProductName     { get; set; } = string.Empty;
        public string  Unit            { get; set; } = string.Empty;
        public int     StockBegin      { get; set; }   // tồn đầu tháng (tính ngược)
        public int     ImportedInMonth { get; set; }   // nhập vào trong tháng
        public int     SoldInMonth     { get; set; }   // bán ra trong tháng
        public int     StockEnd        { get; set; }   // tồn cuối tháng (tính ngược)
        public decimal ImportPrice     { get; set; }
    }

    public class MonthDetailViewModel
    {
        public int    Year  { get; set; }
        public int    Month { get; set; }
        public string Label => $"Tháng {Month}/{Year}";

        public List<DoAn.Models.PurchaseReceipt> Receipts  { get; set; } = new();
        public List<DoAn.Models.Order>           Orders    { get; set; } = new();
        public List<MonthStockRow>               StockRows { get; set; } = new();

        public decimal TotalImport   => Receipts.Sum(r => r.TotalAmount);
        public decimal TotalRevenue  => Orders.Sum(o => o.TotalAmount);
        public int     TotalOrderQty => Orders.Count;
    }}
