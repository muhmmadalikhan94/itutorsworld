using Microsoft.EntityFrameworkCore;
using iTutorsWorld.API.Models;

namespace iTutorsWorld.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        
        public DbSet<User> Users { get; set; }
        public DbSet<TeacherRequest> TeacherRequests { get; set; }
        public DbSet<Timetable> Timetables { get; set; }
        public DbSet<Marks> Marks { get; set; }
        public DbSet<Homework> Homework { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Configure indexes
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
                
            modelBuilder.Entity<TeacherRequest>()
                .HasIndex(t => t.Email)
                .IsUnique();
        }
    }
}