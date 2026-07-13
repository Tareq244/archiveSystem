using System.ComponentModel.DataAnnotations;

namespace archiveSystem.Models.dataBase
{
    public class Users : Base
    {
        [Key]
        public int UserId { get; set; }
        [Required]
        [StringLength(100)]
        [Display(Name = "First Name")]
        
        public string Firstname { get; set; }
        [StringLength(100)]
        [Display(Name = "Last Name")]
        public string Lastname { get; set; }
        [StringLength(100)]
        [Display(Name = "Email")]
        public string Email { get; set; }
        [StringLength(100)]
        [Display(Name = "Password")]
        public string Password { get; set; }
        public virtual ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
    }
}
