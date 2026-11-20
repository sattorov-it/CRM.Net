using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class GroupRepository(ApplicationDbContext appDbContext) : IGroupRepository
{
    private readonly ApplicationDbContext _context = appDbContext;

    public async Task<bool> AddGroupAsync(Groups group)
    {
        _context.Groups.Add(group);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> UpdateGroupAsync(Groups group)
    {
        var g = await _context.Groups.FirstOrDefaultAsync(x => x.Id == group.Id);
        if (g != null)
        {
            g.GroupName = group.GroupName;
            g.CourseId = group.CourseId;
            g.MentorId = group.MentorId;
            g.StartDate = group.StartDate;
            g.EndDate = group.EndDate;
        }
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeleteGroupAsync(int groupId)
    {
        var group = await _context.Groups
            .Include(x => x.StudentGroups)
            .FirstOrDefaultAsync(x => x.Id == groupId);
        if (group == null || group.StudentGroups.Count > 0)
        {
            return false;
        }
        _context.Groups.Remove(group);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<Groups?> GetGroupAsync(int groupId)
    {
        return await _context.Groups.FirstOrDefaultAsync(x => x.Id == groupId);
    }

    public async Task<List<Groups>> GetGroupsAsync()
    {
        return await _context.Groups.OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<List<Groups>> GetStudentsPerGroupAsync()
    {
        return await _context.Groups
            .Include(g => g.StudentGroups)
            .OrderBy(g => g.Id)
            .ToListAsync();
    }

    public async Task<List<Groups>> GetEmptyGroupsAsync()
    {
        return await _context.Groups
            .Where(g => !g.StudentGroups.Any())
            .ToListAsync();
    }
}