using infigo_internship_task.Models;
using Microsoft.EntityFrameworkCore;

namespace infigo_internship_task.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options) {
    
    public DbSet<Project> Projects => Set<Project>();
    
    public DbSet<TaskItem> TaskItems => Set<TaskItem>();
    
    public DbSet<ChecklistItem> ChecklistItems => Set<ChecklistItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Project>(model => 
            {
                model.HasKey(m => m.Id);
                model.Property(m => m.Name).IsRequired().HasMaxLength(200);
                model.Property(m => m.Description).IsRequired().HasMaxLength(1000);
            });
        
        modelBuilder.Entity<TaskItem>(model => 
        {
            model.HasKey(m => m.Id);
            model.Property(m => m.Title).IsRequired().HasMaxLength(200);
            model.Property(m => m.Description).IsRequired().HasMaxLength(1000);
            model.HasOne(m => m.Project)
                .WithMany(p => p.Tasks)
                .HasForeignKey(m => m.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        
        modelBuilder.Entity<ChecklistItem>(model => 
        {
            model.HasKey(m => m.Id);
            model.Property(m => m.Title).IsRequired().HasMaxLength(200);
            model.HasOne(m => m.TaskItem)
                .WithMany(p => p.ChecklistItems)
                .HasForeignKey(m => m.TaskItemId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder) {
        modelBuilder.Entity<Project>().HasData(
            new
            {
                Id = 1,
                Name = "Website Redesign",
                Description = "Redesign the company website with a modern look and improved user experience."
            },
            new
            {
                Id = 2,
                Name = "Mobile App Development",
                Description = "Develop a cross-platform mobile application for customer engagement."
            },
            new
            {
                Id = 3,
                Name = "Database Migration",
                Description = "Migrate legacy database to the new cloud infrastructure."
            }
        );

        var seedDate = new DateTime(2026, 1, 1);

        modelBuilder.Entity<TaskItem>().HasData(
            new
            {
                Id = 1,
                ProjectId = 1,
                Title = "Create wireframes",
                Description = "Design initial wireframes for the homepage and key landing pages.",
                IsCompleted = true,
                DueDate = (DateTime?)seedDate.AddDays(7)
            },
            new
            {
                Id = 2,
                ProjectId = 1,
                Title = "Implement responsive design",
                Description = "Ensure the website works well on all device sizes.",
                IsCompleted = false,
                DueDate = (DateTime?)seedDate.AddDays(14)
            },
            new
            {
                Id = 3,
                ProjectId = 1,
                Title = "Set up analytics",
                Description = "Integrate Google Analytics and set up conversion tracking.",
                IsCompleted = false,
                DueDate = (DateTime?)seedDate.AddDays(21)
            },
            new
            {
                Id = 4,
                ProjectId = 2,
                Title = "Define app requirements",
                Description = "Document all functional and non-functional requirements.",
                IsCompleted = true,
                DueDate = (DateTime?)seedDate.AddDays(5)
            },
            new
            {
                Id = 5,
                ProjectId = 2,
                Title = "Design UI mockups",
                Description = "Create detailed UI mockups for all screens.",
                IsCompleted = true,
                DueDate = (DateTime?)seedDate.AddDays(10)
            },
            new
            {
                Id = 6,
                ProjectId = 2,
                Title = "Implement authentication",
                Description = "Build user authentication and authorization module.",
                IsCompleted = false,
                DueDate = (DateTime?)seedDate.AddDays(20)
            },
            new
            {
                Id = 7,
                ProjectId = 3,
                Title = "Analyze current schema",
                Description = "Document the existing database schema and relationships.",
                IsCompleted = true,
                DueDate = (DateTime?)seedDate.AddDays(3)
            },
            new
            {
                Id = 8,
                ProjectId = 3,
                Title = "Create migration scripts",
                Description = "Write scripts to migrate data to the new database.",
                IsCompleted = false,
                DueDate = (DateTime?)seedDate.AddDays(15)
            }
        );
    }
}