using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DoAn.Models.ViewModels
{
    public class CheckoutItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string? Image { get; set; }
        public string? Unit { get; set; }
    }

    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập họ tên người nhận")]
        [StringLength(100)]
        [Display(Name = "Họ và tên")]
        public string ReceiverName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [StringLength(20)]
        [Display(Name = "Số điện thoại")]
        public string ReceiverPhone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ nhận hàng")]
        [StringLength(500)]
        [Display(Name = "Địa chỉ nhận hàng")]
        public string AddressDetail { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Display(Name = "Phương thức thanh toán")]
        public string PaymentMethod { get; set; } = "COD - Thanh toán khi nhận hàng";

        [StringLength(1000)]
        [Display(Name = "Ghi chú đơn hàng")]
        public string? Note { get; set; }

        [StringLength(100)]
        [Display(Name = "Mã voucher")]
        public string? VoucherCode { get; set; }

        [StringLength(50)]
        [Display(Name = "Mã voucher sản phẩm")]
        public string? ProductVoucherCode { get; set; }

        [Display(Name = "Giảm giá sản phẩm")]
        public decimal ProductDiscount { get; set; } = 0;

        [StringLength(50)]
        [Display(Name = "Mã voucher vận chuyển")]
        public string? ShippingVoucherCode { get; set; }

        [Display(Name = "Giảm phí vận chuyển")]
        public decimal ShippingDiscount { get; set; } = 0;

        [Display(Name = "Tổng tiền giảm giá")]
        public decimal DiscountAmount { get; set; } = 0;

        public List<CheckoutItemDto> Items { get; set; } = new List<CheckoutItemDto>();
    }
}
