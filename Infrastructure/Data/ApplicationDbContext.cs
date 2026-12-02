using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Students> Students { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<Mentors> Mentors { get; set; }
    public DbSet<Groups> Groups { get; set; }
    public DbSet<StudentGroups> StudentGroups { get; set; }
    public DbSet<AppUser> AppUsers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>()
            .HasIndex(x => x.Username)
            .IsUnique();

        modelBuilder.Entity<Students>(entity =>
        {
            entity.HasIndex(s => s.Email).IsUnique();
        });

        modelBuilder.Entity<Groups>(entity =>
        {
            entity.HasOne(g => g.Course)
                  .WithMany(c => c.Groups)
                  .HasForeignKey(g => g.CourseId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(g => g.Mentor)
                  .WithMany(m => m.Groups)
                  .HasForeignKey(g => g.MentorId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<StudentGroups>(entity =>
        {
            entity.HasOne(sg => sg.Student)
                  .WithMany(s => s.StudentGroups)
                  .HasForeignKey(sg => sg.StudentId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(sg => sg.Group)
                  .WithMany(g => g.StudentGroups)
                  .HasForeignKey(sg => sg.GroupId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}