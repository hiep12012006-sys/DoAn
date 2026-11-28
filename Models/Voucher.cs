using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn.Models
{
    [Table("Vouchers")]
    public class Voucher
    {
        [Key]
        public int VoucherID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã voucher")]
        [StringLength(50)]
        [Display(Name = "Mã voucher")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tiêu đề voucher")]
        [StringLength(255)]
        [Display(Name = "Tiêu đề")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [Display(Name = "Loại voucher")]
        public string VoucherType { get; set; } = "PRODUCT"; // 'PRODUCT' hoặc 'SHIPPING'

        [Required]
        [StringLength(20)]
        [Display(Name = "Kiểu giảm giá")]
        public string DiscountType { get; set; } = "FIXED"; // 'FIXED' hoặc 'PERCENT'

        [Required(ErrorMessage = "Vui lòng nhập giá trị giảm")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Giá trị giảm")]
        public decimal DiscountValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Đơn tối thiểu")]
        public decimal MinOrderAmount { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Giảm tối đa")]
        public decimal? MaxDiscount { get; set; }

        [Display(Name = "Tổng số lượng")]
        public int TotalQuantity { get; set; } = 100;

        [Display(Name = "Số lượng còn lại")]
        public int RemainingQuantity { get; set; } = 100;

        [Display(Name = "Số lượng tối đa mỗi khách")]
        public int MaxPerUser { get; set; } = 3;

        [Display(Name = "Ngày bắt đầu")]
        public DateTime? StartDate { get; set; }

        [Display(Name = "Ngày kết thúc")]
        public DateTime? EndDate { get; set; }

        [Display(Name = "Kích hoạt")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<UserVoucher> UserVouchers { get; set; } = new List<UserVoucher>();
    }
}
