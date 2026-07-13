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

        // DbSets for all tables
        public DbSet<Users> Users { get; set; }
        public DbSet<Attachment> Attachments { get; set; }
        public DbSet<Models.dataBase.Type> Types { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Users table configuration
            modelBuilder.Entity<Users>(entity =>
            {
                entity.HasKey(e => e.UserId);
                entity.Property(e => e.Firstname).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Lastname).HasMaxLength(100);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.Password).HasMaxLength(100);

                // Index for faster lookups
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // Attachment table configuration
            modelBuilder.Entity<Attachment>(entity =>
            {
                entity.HasKey(e => e.AttachmentId);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.FilePath).HasMaxLength(500);
                entity.Property(e => e.FileExtension).HasMaxLength(50);

                // Self-referencing relationship (Parent - Children)
                entity.HasOne(e => e.Parent)
                    .WithMany(e => e.Children)
                    .HasForeignKey(e => e.ParentId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Relationship with Type
                entity.HasOne(e => e.Type)
                    .WithMany()
                    .HasForeignKey(e => e.TypeId)
                    .OnDelete(DeleteBehavior.Restrict);
                // Relationship with User
                entity.HasOne(e => e.User)
                      .WithMany(u => u.Attachments)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Indexes for performance
                entity.HasIndex(e => e.ParentId);
                entity.HasIndex(e => e.TypeId);
                entity.HasIndex(e => e.Level);
                entity.HasIndex(e => e.IsDeleted);
                entity.HasIndex(e => new { e.ParentId, e.TypeId, e.IsDeleted });
            });

            // Type table configuration
            modelBuilder.Entity<Models.dataBase.Type>(entity =>
            {
                entity.HasKey(e => e.TypeId);
                entity.Property(e => e.TypeName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.IconClass).HasMaxLength(50);

                // Seed default types
                entity.HasData(
                    new Models.dataBase.Type { TypeId = 1, TypeName = "Folder", IconClass = "fa-folder" },
                    new Models.dataBase.Type { TypeId = 2, TypeName = "File", IconClass = "fa-file" },
                    new Models.dataBase.Type { TypeId = 3, TypeName = "Image", IconClass = "fa-image" },
                    new Models.dataBase.Type { TypeId = 4, TypeName = "Document", IconClass = "fa-file-pdf" }
                );
            });

            // Seed admin user (optional)
            modelBuilder.Entity<Users>().HasData(
                new Users
                {
                    UserId = 1,
                    Firstname = "Admin",
                    Lastname = "User",
                    Email = "admin@example.com",
                    Password = "admin123", // In production, hash this!
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = false
                }
            );
        }
    }
}