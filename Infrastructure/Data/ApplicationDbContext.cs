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
        modelBuilder.Entity<Students>()
            .HasIndex(s => s.Email)
            .IsUnique();

        modelBuilder.Entity<Mentors>()
            .HasIndex(m => m.Email)
            .IsUnique();

        modelBuilder.Entity<Course>()
            .HasIndex(c => c.Title)
            .IsUnique();

        modelBuilder.Entity<Course>()
            .HasMany(c => c.Groups)
            .WithOne(g => g.Course)
            .HasForeignKey(g => g.CourseId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Mentors>()
            .HasMany(m => m.Groups)
            .WithOne(g => g.Mentor)
            .HasForeignKey(g => g.MentorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Students>()
            .HasMany(s => s.StudentGroups)
            .WithOne(sg => sg.Student)
            .HasForeignKey(sg => sg.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Groups>()
            .HasMany(g => g.StudentGroups)
            .WithOne(sg => sg.Group)
            .HasForeignKey(sg => sg.GroupId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AppUser>()
            .HasIndex(x => x.Username)
            .IsUnique();
    }
}