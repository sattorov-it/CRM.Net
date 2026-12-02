using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class MentorRepository(ApplicationDbContext appDbContext) : IMentorRepository
{
    private readonly ApplicationDbContext _context = appDbContext;

    public async Task<bool> AddMentorAsync(Mentors mentor)
    {
        _context.Mentors.Add(mentor);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> UpdateMentorAsync(Mentors mentor)
    {
        var m = await _context.Mentors.FirstOrDefaultAsync(x => x.Id == mentor.Id);
        if (m != null)
        {
            m.FullName = mentor.FullName;
            m.Email = mentor.Email;
            m.Phone = mentor.Phone;
            m.Specialization = mentor.Specialization;
        }
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeleteMentorAsync(int mentorId)
    {
        var mentor = await _context.Mentors
            .Include(x => x.Groups)
            .FirstOrDefaultAsync(x => x.Id == mentorId);
        if (mentor == null || mentor.Groups.Count > 0)
        {
            return false;
        }
        _context.Mentors.Remove(mentor);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<Mentors?> GetMentorAsync(int mentorId)
    {
        return await _context.Mentors.FirstOrDefaultAsync(x => x.Id == mentorId);
    }

    public async Task<(List<Mentors> Mentors, int TotalRecords)> GetMentorsAsync(MentorFilter filter)
    {
        var mentors = _context.Mentors.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            mentors = mentors.Where(x => x.FullName.ToLower().Contains(filter.Name.ToLower()));
        }

        if (!string.IsNullOrWhiteSpace(filter.Specialization))
        {
            mentors = mentors.Where(x => x.Specialization.ToLower().Contains(filter.Specialization.ToLower()));
        }

        var totalRecords = await mentors.CountAsync();
        var offset = ((long)filter.Page - 1) * filter.PageSize;
        if (offset > int.MaxValue)
        {
            return (new List<Mentors>(), totalRecords);
        }

        var pageMentors = await mentors
            .OrderBy(x => x.Id)
            .Skip((int)offset)
            .Take(filter.PageSize)
            .ToListAsync();

        return (pageMentors, totalRecords);
    }

    public async Task<int> GetAmountOfMentorsAsync(MentorFilter filter)
    {
        var mentors = _context.Mentors.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            mentors = mentors.Where(x => x.FullName.ToLower().Contains(filter.Name.ToLower()));
        }

        if (!string.IsNullOrWhiteSpace(filter.Specialization))
        {
            mentors = mentors.Where(x => x.Specialization.ToLower().Contains(filter.Specialization.ToLower()));
        }

        return await mentors.CountAsync();
    }

    public async Task<Mentors?> GetMentorWithMostStudentsAsync()
    {
        return await _context.Mentors
            .Include(m => m.Groups)
            .ThenInclude(g => g.StudentGroups)
            .Where(m => m.Groups.Any(g => g.StudentGroups.Any()))
            .OrderByDescending(m => m.Groups.SelectMany(g => g.StudentGroups).Count())
            .FirstOrDefaultAsync();
    }

    public async Task<List<Mentors>> GetMentorsWithMultipleCoursesAsync()
    {
        return await _context.Mentors
            .Include(m => m.Groups)
            .Where(m => m.Groups.Select(g => g.CourseId).Distinct().Count() > 1)
            .ToListAsync();
    }
}