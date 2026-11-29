using System;
using System.Collections.Generic;
using DoAn.Models;

namespace DoAn.Areas.Admin.Models
{
    public class SupplierProductSummaryDto
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Unit { get; set; } = "Món";
        public int TotalQuantity { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal LastImportPrice { get; set; }
        public DateTime LastImportDate { get; set; }
        public int ReceiptCount { get; set; }
    }

    public class SupplierDetailsViewModel
    {
        public Supplier Supplier { get; set; } = new();

        public int? SelectedYear { get; set; }
        public int? SelectedMonth { get; set; }
        public List<int> AvailableYears { get; set; } = new();

        // Thống kê trong kỳ đang lọc (mặc định là từ trước tới nay)
        public List<PurchaseReceipt> Receipts { get; set; } = new();
        public List<SupplierProductSummaryDto> ProductSummaries { get; set; } = new();

        public int FilteredReceiptCount => Receipts.Count;
        public decimal FilteredTotalAmount { get; set; }
        public int FilteredTotalQuantity { get; set; }
        public DateTime? LastReceiptDate { get; set; }

        // Tổng từ trước tới nay (để so sánh khi đang lọc)
        public int AllTimeReceiptCount { get; set; }
        public decimal AllTimeTotalAmount { get; set; }
    }
}
