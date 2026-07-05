using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace archiveSystem.Models.dataBase
{
    public class Attachment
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
        [JsonIgnore]  // لمنع الـ Circular Reference في JSON
        public virtual Attachment Parent { get; set; }

        [Required]
        [Display(Name = "Level")]
        public int Level { get; set; } = 0;

        [Required]
        [Display(Name = "Sort Order")]
        public int SortOrder { get; set; } = 0;

        // النوع (Folder, File, ...)
        [Required]
        public int TypeId { get; set; }

        [ForeignKey("TypeId")]
        public virtual Type Type { get; set; }

        // خصائص الملفات
        [StringLength(500)]
        [Display(Name = "File Path")]
        public string FilePath { get; set; }

        [Display(Name = "File Size (Bytes)")]
        public long? FileSize { get; set; }

        [StringLength(50)]
        [Display(Name = "File Extension")]
        public string? FileExtension { get; set; }

        [StringLength(100)]
        [Display(Name = "MIME Type")]
        public string MimeType { get; set; }

        // خصائص إدارية
        [StringLength(100)]
        [Display(Name = "Created By")]
        public string? CreatedBy { get; set; }

        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Display(Name = "Updated At")]
        public DateTime? UpdatedAt { get; set; }

        [Display(Name = "Is Deleted")]
        public bool IsDeleted { get; set; } = false;

        // الأبناء (للمجلدات فقط)
        [InverseProperty("Parent")]
        [JsonIgnore]  // لمنع الـ Circular Reference
        public virtual ICollection<Attachment> Children { get; set; } = new List<Attachment>();
    }
}