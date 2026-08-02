using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace archiveSystem.Models.dataBase
{
    public class Type
    {
        [Key]
        public int TypeId { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Type Name")]
        public string TypeName { get; set; }

        [Display(Name = "Icon Class")]
        public string IconClass { get; set; }
        public string? IconColor { get; set; }
    }
}