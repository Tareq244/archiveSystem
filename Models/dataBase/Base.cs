using System.ComponentModel.DataAnnotations;

namespace archiveSystem.Models.dataBase
{
    public class Base
    {
        [StringLength(100)]
        [Display(Name = "Created By")]
        public string? CreatedBy { get; set; }
        [StringLength(100)]
        [Display(Name = "Updated By")]
        public string? UpdatedBy { get; set; }
        [StringLength(100)]
        [Display(Name = "Deleted By")]
        public string? DeletedBy { get; set; }
        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        [Display(Name = "Updated At")]
        public DateTime? UpdatedAt { get; set; }
        [Display(Name = "Deleted At")]
        public DateTime? DeletedAt { get; set; }
        [Display(Name = "Is Deleted")]
        public bool IsDeleted { get; set; } = false;
    }
}
