
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure unique constraint for Email
            modelBuilder.Entity<Student>()
                .HasIndex(s => s.Email)
                .IsUnique();

            // Configure Course dropdown values
            modelBuilder.Entity<Student>()
                .Property(s => s.Course)
                .HasConversion<string>();
         
            modelBuilder.Entity<Student>()
                 .Property(s => s.CreatedAt)
                 .HasDefaultValueSql("GETDATE()");

 
        }
    }
}