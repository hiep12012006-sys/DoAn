using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn.Models
{
    [Table("PurchaseReceiptDetails")]
    public class PurchaseReceiptDetail
    {
        [Key]
        public int DetailID { get; set; }

        [Required]
        public int PurchaseReceiptID { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn sản phẩm")]
        [Display(Name = "Sản phẩm")]
        public int ProductID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số lượng nhập")]
        [Range(1, 100000, ErrorMessage = "Số lượng nhập phải từ 1 trở lên")]
        [Display(Name = "Số lượng")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giá nhập")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Giá nhập (VNĐ)")]
        public decimal ImportPrice { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Thành tiền")]
        public decimal LineTotal { get; set; }

        [ForeignKey("PurchaseReceiptID")]
        public virtual PurchaseReceipt? PurchaseReceipt { get; set; }

        [ForeignKey("ProductID")]
        public virtual Products? Product { get; set; }
    }
}
