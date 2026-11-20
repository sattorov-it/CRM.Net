using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CourseRepository(ApplicationDbContext appDbContext) : ICourseRepository
{
    private readonly ApplicationDbContext _context = appDbContext;

    public async Task<bool> AddCourseAsync(Course course)
    {
        _context.Courses.Add(course);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> UpdateCourseAsync(Course course)
    {
        var c = await _context.Courses.FirstOrDefaultAsync(x => x.Id == course.Id);
        if (c != null)
        {
            c.Title = course.Title;
            c.Description = course.Description;
            c.DurationWeeks = course.DurationWeeks;
        }
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeleteCourseAsync(int courseId)
    {
        var course = await _context.Courses
            .Include(x => x.Groups)
            .FirstOrDefaultAsync(x => x.Id == courseId);
        if (course == null || course.Groups.Count > 0)
        {
            return false;
        }
        _context.Courses.Remove(course);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<Course?> GetCourseAsync(int courseId)
    {
        return await _context.Courses.FirstOrDefaultAsync(x => x.Id == courseId);
    }

    public async Task<List<Course>> GetCoursesAsync()
    {
        return await _context.Courses.OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<List<Course>> GetStudentsPerCourseAsync()
    {
        return await _context.Courses
            .Include(c => c.Groups)
            .ThenInclude(g => g.StudentGroups)
            .OrderBy(c => c.Id)
            .ToListAsync();
    }

    public async Task<Course?> GetMostPopularCourseAsync()
    {
        return await _context.Courses
            .Include(c => c.Groups)
            .ThenInclude(g => g.StudentGroups)
            .OrderByDescending(c => c.Groups.SelectMany(g => g.StudentGroups).Select(sg => sg.StudentId).Distinct().Count())
            .ThenBy(c => c.Title)
            .FirstOrDefaultAsync();
    }

    public async Task<List<Course>> GetLeastPopularCoursesAsync()
    {
        return await _context.Courses
            .Include(c => c.Groups)
            .ThenInclude(g => g.StudentGroups)
            .OrderBy(c => c.Groups.SelectMany(g => g.StudentGroups).Select(sg => sg.StudentId).Distinct().Count())
            .ThenBy(c => c.Title)
            .Take(3)
            .ToListAsync();
    }

    public async Task<List<Course>> GetTopThreeCoursesAsync()
    {
        return await _context.Courses
            .Include(c => c.Groups)
            .ThenInclude(g => g.StudentGroups)
            .OrderByDescending(c => c.Groups.SelectMany(g => g.StudentGroups).Select(sg => sg.StudentId).Distinct().Count())
            .ThenBy(c => c.Title)
            .Take(3)
            .ToListAsync();
    }
}