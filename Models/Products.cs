using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn.Models
{
    [Table("Products")]
    public class Products
    {
        [Key]
        public int ProductID { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn danh mục")]
        [Display(Name = "Danh mục")]
        public int CategoryID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
        [StringLength(200, ErrorMessage = "Tên sản phẩm không quá 200 ký tự")]
        [Display(Name = "Tên sản phẩm")]
        public string ProductName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập đơn vị tính")]
        [StringLength(50)]
        [Display(Name = "Đơn vị tính")]
        public string Unit { get; set; } = "Gói";

        [Required(ErrorMessage = "Vui lòng nhập giá nhập")]
        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Giá nhập (VNĐ)")]
        [Range(0, 1000000000, ErrorMessage = "Giá nhập phải lớn hơn hoặc bằng 0")]
        public decimal ImportPrice { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giá bán")]
        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Giá bán (VNĐ)")]
        [Range(0, 1000000000, ErrorMessage = "Giá bán phải lớn hơn hoặc bằng 0")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số lượng tồn")]
        [Display(Name = "Số lượng tồn")]
        [Range(0, 1000000, ErrorMessage = "Số lượng tồn phải không âm")]
        public int StockQuantity { get; set; }

        [StringLength(1000)]
        [Display(Name = "Hình ảnh")]
        public string? ImageURL { get; set; }

        [StringLength(1000)]
        [Display(Name = "Mô tả")]
        public string? Description { get; set; }

        [Display(Name = "Hạn sử dụng")]
        [DataType(DataType.Date)]
        public DateTime? ExpiryDate { get; set; }

        [StringLength(50)]
        [Display(Name = "Mã vạch / SKU")]
        public string? SKU { get; set; }

        // Navigation property
        [ForeignKey("CategoryID")]
        public virtual Category? Category { get; set; }
    }
}
