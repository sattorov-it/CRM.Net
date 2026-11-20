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

    public async Task<List<Mentors>> GetMentorsAsync()
    {
        return await _context.Mentors.OrderBy(x => x.Id).ToListAsync();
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