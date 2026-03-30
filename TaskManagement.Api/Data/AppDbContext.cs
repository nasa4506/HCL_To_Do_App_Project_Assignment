using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Models;

namespace TaskManagement.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<TaskItem> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TaskItem>().HasData(
                new TaskItem { Id = 1, Title = "Learn Clean Architecture", Description = "Study how to build clean .NET apps", IsCompleted = true, Priority = TaskPriority.High, Category = "Learning", CreatedAt = DateTime.UtcNow.AddDays(-5) },
                new TaskItem { Id = 2, Title = "Build Task App", Description = "Implement frontend and backend", IsCompleted = false, Priority = TaskPriority.High, Category = "Work", DueDate = DateTime.UtcNow.AddDays(3), CreatedAt = DateTime.UtcNow.AddDays(-2) },
                new TaskItem { Id = 3, Title = "Buy Groceries", Description = "Milk, eggs, bread, and vegetables", IsCompleted = false, Priority = TaskPriority.Low, Category = "Shopping", DueDate = DateTime.UtcNow.AddDays(1), CreatedAt = DateTime.UtcNow.AddDays(-1) },
                new TaskItem { Id = 4, Title = "Morning Workout", Description = "30 min cardio + stretching", IsCompleted = true, Priority = TaskPriority.Medium, Category = "Personal", CreatedAt = DateTime.UtcNow.AddDays(-3) },
                new TaskItem { Id = 5, Title = "Team Meeting Prep", Description = "Prepare slides for sprint review", IsCompleted = false, Priority = TaskPriority.High, Category = "Work", DueDate = DateTime.UtcNow.AddDays(2), CreatedAt = DateTime.UtcNow }
            );
        }
    }
}
