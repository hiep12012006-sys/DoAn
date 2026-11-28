using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn.Models
{
    [Table("UserVouchers")]
    public class UserVoucher
    {
        [Key]
        public int UserVoucherID { get; set; }

        [Required]
        public int UserID { get; set; }

        [Required]
        public int VoucherID { get; set; }

        [Display(Name = "Số lượng sở hữu")]
        public int Quantity { get; set; } = 1;

        [Display(Name = "Thời gian lưu")]
        public DateTime ClaimedAt { get; set; } = DateTime.Now;

        [ForeignKey("UserID")]
        public virtual User? User { get; set; }

        [ForeignKey("VoucherID")]
        public virtual Voucher? Voucher { get; set; }
    }
}
