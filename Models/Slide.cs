using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn.Models
{
    [Table("Slides")]
    public class Slide
    {
        [Key]
        public int SlideID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tiêu đề slide")]
        [StringLength(200)]
        [Display(Name = "Tiêu đề")]
        public string Title { get; set; } = string.Empty;

        [StringLength(300)]
        [Display(Name = "Mô tả phụ")]
        public string? SubTitle { get; set; }

        [StringLength(500)]
        [Display(Name = "Hình ảnh")]
        public string? Image { get; set; }

        [StringLength(500)]
        [Display(Name = "Liên kết khi click")]
        public string? Link { get; set; } = "/sanpham";

        [Display(Name = "Thứ tự hiển thị")]
        public int? DisplayOrder { get; set; } = 1;

        [Display(Name = "Hiển thị")]
        public bool IsActive { get; set; } = true;
    }
}
