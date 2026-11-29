using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn.Models
{
    [Table("Promotions")]
    public class Promotion
    {
        [Key]
        public int PromotionID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên chương trình khuyến mãi")]
        [StringLength(200)]
        [Display(Name = "Tên chương trình")]
        public string PromotionName { get; set; } = string.Empty;

        [StringLength(1000)]
        [Display(Name = "Mô tả chương trình")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn thời gian bắt đầu")]
        [Display(Name = "Thời gian bắt đầu")]
        public DateTime StartAt { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Vui lòng chọn thời gian kết thúc")]
        [Display(Name = "Thời gian kết thúc")]
        public DateTime EndAt { get; set; } = DateTime.Now.AddDays(7);

        [Display(Name = "Kích hoạt (Bật/Tắt)")]
        public bool IsActive { get; set; } = true;

        public virtual ICollection<PromotionProduct> PromotionProducts { get; set; } = new List<PromotionProduct>();

        [NotMapped]
        public bool IsActiveNow => IsActive && DateTime.Now >= StartAt && DateTime.Now <= EndAt;
    }
}
