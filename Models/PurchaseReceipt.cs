using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn.Models
{
    [Table("PurchaseReceipts")]
    public class PurchaseReceipt
    {
        [Key]
        public int PurchaseReceiptID { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn nhà cung cấp")]
        [Display(Name = "Nhà cung cấp")]
        public int SupplierID { get; set; }

        [Required]
        [Display(Name = "Người lập phiếu")]
        public int UserID { get; set; }

        [Required]
        [Display(Name = "Ngày nhập kho")]
        public DateTime ReceiptDate { get; set; } = DateTime.Now;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Tổng tiền nhập")]
        public decimal TotalAmount { get; set; } = 0;

        [ForeignKey("SupplierID")]
        public virtual Supplier? Supplier { get; set; }

        [ForeignKey("UserID")]
        public virtual User? User { get; set; }

        public virtual ICollection<PurchaseReceiptDetail> PurchaseReceiptDetails { get; set; } = new List<PurchaseReceiptDetail>();
    }
}
