using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn.Models
{
    [Table("tblMenu")]
    public class tblMenu
    {
        [Key]
        public int MenuID { get; set; }

        [StringLength(50)]
        [Display(Name = "Tên menu")]
        public string? MenuName { get; set; }

        [Display(Name = "Kích hoạt")]
        public bool IsActive { get; set; } = true;

        [StringLength(50)]
        public string? ControllerName { get; set; }

        [StringLength(50)]
        public string? ActionName { get; set; }

        public int? Levels { get; set; }
        public int? ParentID { get; set; }

        [StringLength(50)]
        public string? Link { get; set; }

        public int? MenuOrder { get; set; }
        public int? Position { get; set; }
    }
}
