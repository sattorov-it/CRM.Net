using Domain.Filters;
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

    public async Task<bool> DeleteCourseAsync(int id)
    {
        var course = await _context.Courses
            .Include(x => x.Groups)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (course != null && course.Groups.Count == 0)
        {
            _context.Courses.Remove(course);
        }
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<Course> GetCourseAsync(int id)
    {
        var course = await _context.Courses.FirstOrDefaultAsync(x => x.Id == id);
        return course ?? new();
    }

    public async Task<(List<Course> Courses, int TotalRecords)> GetCoursesAsync(CourseFilter filter)
    {
        var courses = _context.Courses.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Title))
        {
            courses = courses.Where(x => x.Title.ToLower().Contains(filter.Title.ToLower()));
        }

        if (filter.MinDurationWeeks.HasValue)
        {
            courses = courses.Where(x => x.DurationWeeks >= filter.MinDurationWeeks.Value);
        }

        if (filter.MaxDurationWeeks.HasValue)
        {
            courses = courses.Where(x => x.DurationWeeks <= filter.MaxDurationWeeks.Value);
        }

        var totalRecords = await courses.CountAsync();
        var offset = ((long)filter.Page - 1) * filter.PageSize;
        if (offset > int.MaxValue)
        {
            return (new List<Course>(), totalRecords);
        }

        var pageCourses = await courses
            .OrderBy(x => x.Id)
            .Skip((int)offset)
            .Take(filter.PageSize)
            .ToListAsync();

        return (pageCourses, totalRecords);
    }

    public async Task<int> GetAmountOfCoursesAsync(CourseFilter filter)
    {
        var courses = _context.Courses.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Title))
        {
            courses = courses.Where(x => x.Title.ToLower().Contains(filter.Title.ToLower()));
        }

        if (filter.MinDurationWeeks.HasValue)
        {
            courses = courses.Where(x => x.DurationWeeks >= filter.MinDurationWeeks.Value);
        }

        if (filter.MaxDurationWeeks.HasValue)
        {
            courses = courses.Where(x => x.DurationWeeks <= filter.MaxDurationWeeks.Value);
        }

        return await courses.CountAsync();
    }

    public async Task<List<Course>> GetStudentsPerCourseAsync()
    {
        return await _context.Courses
            .Include(x => x.Groups)
            .ThenInclude(x => x.StudentGroups)
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<Course?> GetMostPopularCourseAsync()
    {
        return await _context.Courses
            .Include(x => x.Groups)
            .ThenInclude(x => x.StudentGroups)
            .OrderByDescending(x => x.Groups.SelectMany(g => g.StudentGroups).Select(sg => sg.StudentId).Distinct().Count())
            .ThenBy(x => x.Title)
            .FirstOrDefaultAsync();
    }

    public async Task<List<Course>> GetLeastPopularCoursesAsync()
    {
        return await _context.Courses
            .Include(x => x.Groups)
            .ThenInclude(x => x.StudentGroups)
            .OrderBy(x => x.Groups.SelectMany(g => g.StudentGroups).Select(sg => sg.StudentId).Distinct().Count())
            .ThenBy(x => x.Title)
            .Take(3)
            .ToListAsync();
    }

    public async Task<List<Course>> GetTopThreeCoursesAsync()
    {
        return await _context.Courses
            .Include(x => x.Groups)
            .ThenInclude(x => x.StudentGroups)
            .OrderByDescending(x => x.Groups.SelectMany(g => g.StudentGroups).Select(sg => sg.StudentId).Distinct().Count())
            .ThenBy(x => x.Title)
            .Take(3)
            .ToListAsync();
    }
}