using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn.Models
{
    [Table("CartItems")]
    public class CartItem
    {
        [Key]
        public int CartItemID { get; set; }

        [Required]
        public int CartID { get; set; }

        [Required]
        public int ProductID { get; set; }

        [Required]
        [Range(1, 9999)]
        public int Quantity { get; set; } = 1;

        [ForeignKey("CartID")]
        public virtual Cart? Cart { get; set; }

        [ForeignKey("ProductID")]
        public virtual Products? Product { get; set; }
    }
}
