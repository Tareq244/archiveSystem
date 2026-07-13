using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
namespace archiveSystem.Models.dataBase
{
    public class Attachment : Base
    {
        [Key]
        public int AttachmentId { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [StringLength(255)]
        [Display(Name = "Attachment Name")]
        public string Name { get; set; }
        [Display(Name = "Description")]
        public string? Description { get; set; }
        public int? ParentId { get; set; }
        [ForeignKey("ParentId")]
        [JsonIgnore]
        public virtual Attachment Parent { get; set; }
        [Required]
        [Display(Name = "Level")]
        public int Level { get; set; } = 0;
        [Required]
        [Display(Name = "Sort Order")]
        public int SortOrder { get; set; } = 0;
        [Required]
        public int TypeId { get; set; }
        [ForeignKey("TypeId")]
        public virtual Type Type { get; set; }
        [StringLength(500)]
        [Display(Name = "File Path")]
        public string FilePath { get; set; }
        [Display(Name = "File Size (Bytes)")]
        public long? FileSize { get; set; }
        [StringLength(50)]
        [Display(Name = "File Extension")]
        public string? FileExtension { get; set; }
        public int? UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual Users? User { get; set; }
        [InverseProperty("Parent")]
        [JsonIgnore]
        public virtual ICollection<Attachment> Children { get; set; } = new List<Attachment>();
    }
}