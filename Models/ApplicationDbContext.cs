using Microsoft.EntityFrameworkCore;
using archiveSystem.Models.dataBase;

namespace archiveSystem.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Attachment> Attachments { get; set; }
        public DbSet<Models.dataBase.Type> Types { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Attachment>()
                .HasOne(a => a.Parent)
                .WithMany(a => a.Children)
                .HasForeignKey(a => a.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Models.dataBase.Type>().HasData(
                new Models.dataBase.Type { TypeId = 1, TypeName = "Folder", IconClass = "fas fa-folder" },
                new Models.dataBase.Type { TypeId = 2, TypeName = "File", IconClass = "fas fa-file" },
                new Models.dataBase.Type { TypeId = 3, TypeName = "Image", IconClass = "fas fa-image" },
                new Models.dataBase.Type { TypeId = 4, TypeName = "PDF", IconClass = "fas fa-file-pdf" },
                new Models.dataBase.Type { TypeId = 5, TypeName = "Word", IconClass = "fas fa-file-word" },
                new Models.dataBase.Type { TypeId = 6, TypeName = "Excel", IconClass = "fas fa-file-excel" },
                new Models.dataBase.Type { TypeId = 7, TypeName = "Video", IconClass = "fas fa-video" },
                new Models.dataBase.Type { TypeId = 8, TypeName = "Audio", IconClass = "fas fa-music" }
            );
        }
    }
}