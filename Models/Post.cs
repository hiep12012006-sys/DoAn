using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn.Models
{
    [Table("Posts")]
    public class Post
    {
        [Key]
        public int PostID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tiêu đề bài viết")]
        [StringLength(250)]
        [Display(Name = "Tiêu đề")]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Tóm tắt ngắn")]
        public string? Abstract { get; set; }

        [Display(Name = "Nội dung bài viết")]
        public string? Contents { get; set; }

        [StringLength(500)]
        [Display(Name = "Ảnh đại diện")]
        public string? Images { get; set; }

        [StringLength(100)]
        [Display(Name = "Tác giả")]
        public string? Author { get; set; } = "Quản trị viên";

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Hiển thị")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Thứ tự")]
        public int? PostOrder { get; set; } = 1;
    }
}
