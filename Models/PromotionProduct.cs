using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn.Models
{
    [Table("PromotionProducts")]
    public class PromotionProduct
    {
        [Key]
        public int PromotionProductID { get; set; }

        [Required]
        public int PromotionID { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn sản phẩm")]
        [Display(Name = "Sản phẩm")]
        public int ProductID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giá khuyến mãi")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Giá khuyến mãi (₫)")]
        public decimal SalePrice { get; set; }

        [ForeignKey("PromotionID")]
        public virtual Promotion? Promotion { get; set; }

        [ForeignKey("ProductID")]
        public virtual Products? Product { get; set; }
    }
}
