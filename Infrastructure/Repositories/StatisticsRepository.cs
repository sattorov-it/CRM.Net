using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class StatisticsRepository(ApplicationDbContext appDbContext) : IStatisticsRepository
{
    private readonly ApplicationDbContext _context = appDbContext;

    public async Task<int> GetTotalStudentsCountAsync()
    {
        return await _context.Students.CountAsync();
    }

    public async Task<int> GetTotalGroupsCountAsync()
    {
        return await _context.Groups.CountAsync();
    }

    public async Task<int> GetTotalCoursesCountAsync()
    {
        return await _context.Courses.CountAsync();
    }

    public async Task<int> GetTotalMentorsCountAsync()
    {
        return await _context.Mentors.CountAsync();
    }

    public async Task<List<DateOnly>> GetAllStartDatesAsync()
    {
        return await _context.Groups
            .Select(x => x.StartDate)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync();
    }
}