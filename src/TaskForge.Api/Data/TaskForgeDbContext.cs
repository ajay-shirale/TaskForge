using Microsoft.EntityFrameworkCore;
using TaskForge.Api.Models;

namespace TaskForge.Api.Data;

public class TaskForgeDbContext(DbContextOptions<TaskForgeDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Email).HasMaxLength(256);
            e.Property(u => u.FullName).HasMaxLength(120);
        });

        modelBuilder.Entity<Project>(e =>
        {
            e.Property(p => p.Name).HasMaxLength(140);
            e.HasIndex(p => p.OwnerId);
            e.HasOne(p => p.Owner).WithMany(u => u.Projects)
             .HasForeignKey(p => p.OwnerId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TaskItem>(e =>
        {
            e.Property(t => t.Title).HasMaxLength(200);
            e.HasIndex(t => new { t.ProjectId, t.Status });
            e.HasIndex(t => t.DueDateUtc);
            e.HasOne(t => t.Project).WithMany(p => p.Tasks)
             .HasForeignKey(t => t.ProjectId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
