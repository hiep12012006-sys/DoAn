using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn.Models
{
    [Table("Notifications")]
    public class Notification
    {
        [Key]
        public int NotificationID { get; set; }

        public int? UserID { get; set; }

        [Required]
        [MaxLength(20)]
        public string TargetRole { get; set; } = "Customer"; // "Admin" or "Customer"

        [Required]
        [MaxLength(255)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        public string Message { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? Link { get; set; }

        [MaxLength(50)]
        public string Type { get; set; } = "Order"; // "NewOrder", "Shipping", "Received", "Cancelled"

        public bool IsRead { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ForeignKey("UserID")]
        public virtual User? User { get; set; }
    }
}
