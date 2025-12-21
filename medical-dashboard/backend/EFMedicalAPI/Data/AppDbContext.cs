using Microsoft.EntityFrameworkCore;
using EFMedicalAPI.Models;

namespace EFMedicalAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<MedicalFile> MedicalFiles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MedicalFile>()
                .Property(e => e.FilePath)
                .HasColumnType("LONGTEXT");
                
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
                
            modelBuilder.Entity<User>()
                .Property(u => u.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP(6)");
                
            modelBuilder.Entity<User>()
                .Property(u => u.ProfilePicture)
                .HasColumnType("LONGTEXT");
        }
    }
}