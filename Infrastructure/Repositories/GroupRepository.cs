using Domain.Filters;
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

    public async Task<bool> DeleteGroupAsync(int id)
    {
        var group = await _context.Groups
            .Include(x => x.StudentGroups)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (group != null && group.StudentGroups.Count == 0)
        {
            _context.Groups.Remove(group);
        }
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<Groups> GetGroupAsync(int id)
    {
        var group = await _context.Groups.FirstOrDefaultAsync(x => x.Id == id);
        return group ?? new();
    }

    public async Task<(List<Groups> Groups, int TotalRecords)> GetGroupsAsync(GroupFilter filter)
    {
        var groups = _context.Groups.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.GroupName))
        {
            groups = groups.Where(x => x.GroupName.ToLower().Contains(filter.GroupName.ToLower()));
        }

        if (filter.CourseId.HasValue)
        {
            groups = groups.Where(x => x.CourseId == filter.CourseId.Value);
        }

        if (filter.MentorId.HasValue)
        {
            groups = groups.Where(x => x.MentorId == filter.MentorId.Value);
        }

        var totalRecords = await groups.CountAsync();
        var offset = ((long)filter.Page - 1) * filter.PageSize;
        if (offset > int.MaxValue)
        {
            return (new List<Groups>(), totalRecords);
        }

        var pageGroups = await groups
            .OrderBy(x => x.Id)
            .Skip((int)offset)
            .Take(filter.PageSize)
            .ToListAsync();

        return (pageGroups, totalRecords);
    }

    public async Task<int> GetAmountOfGroupsAsync(GroupFilter filter)
    {
        var groups = _context.Groups.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.GroupName))
        {
            groups = groups.Where(x => x.GroupName.ToLower().Contains(filter.GroupName.ToLower()));
        }

        if (filter.CourseId.HasValue)
        {
            groups = groups.Where(x => x.CourseId == filter.CourseId.Value);
        }

        if (filter.MentorId.HasValue)
        {
            groups = groups.Where(x => x.MentorId == filter.MentorId.Value);
        }

        return await groups.CountAsync();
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