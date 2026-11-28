using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn.Models
{
    [Table("UserAddresses")]
    public class UserAddress
    {
        [Key]
        public int AddressID { get; set; }

        public int UserID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên người nhận")]
        [StringLength(100)]
        [Display(Name = "Họ tên người nhận")]
        public string ReceiverName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [StringLength(20)]
        [Display(Name = "Số điện thoại")]
        public string ReceiverPhone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ nhận hàng")]
        [StringLength(500)]
        [Display(Name = "Địa chỉ chi tiết")]
        public string AddressDetail { get; set; } = string.Empty;

        [Display(Name = "Địa chỉ mặc định")]
        public bool IsDefault { get; set; } = false;

        [ForeignKey("UserID")]
        public virtual User? User { get; set; }
    }
}
