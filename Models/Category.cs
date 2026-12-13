using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn.Models
{
    [Table("Categories")]
    public class Category
    {
        [Key]
        public int CategoryID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên danh mục")]
        [StringLength(100)]
        [Display(Name = "Tên danh mục")]
        public string CategoryName { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Mô tả")]
        public string? Description { get; set; }

        [Display(Name = "Thứ tự hiển thị")]
        [Range(1, 999, ErrorMessage = "Thứ tự hiển thị phải từ 1 đến 999")]
        public int DisplayOrder { get; set; } = 1;

        [Display(Name = "Trạng thái hiển thị")]
        public bool IsActive { get; set; } = true;

        public virtual ICollection<Products>? Products { get; set; }
    }
}
