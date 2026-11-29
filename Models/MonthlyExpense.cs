using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn.Models
{
    /// <summary>
    /// Chi phí cố định/phát sinh nhập tay theo từng tháng
    /// </summary>
    [Table("MonthlyExpenses")]
    public class MonthlyExpense
    {
        [Key]
        public int ExpenseID { get; set; }

        [Required]
        [Display(Name = "Năm")]
        public int Year { get; set; }

        [Required]
        [Range(1, 12)]
        [Display(Name = "Tháng")]
        public int Month { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Tên khoản chi")]
        public string ExpenseName { get; set; } = string.Empty;

        /// <summary>
        /// Phân loại: Rent | Utilities | Salary | Shipping | Damage | Other
        /// </summary>
        [Required]
        [StringLength(50)]
        [Display(Name = "Loại chi phí")]
        public string Category { get; set; } = "Other";

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 999999999)]
        [Display(Name = "Số tiền (VNĐ)")]
        public decimal Amount { get; set; }

        [StringLength(500)]
        [Display(Name = "Ghi chú")]
        public string? Note { get; set; }

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
