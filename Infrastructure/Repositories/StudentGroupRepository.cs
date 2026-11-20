using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class StudentGroupRepository(ApplicationDbContext appDbContext) : IStudentGroupRepository
{
    private readonly ApplicationDbContext _context = appDbContext;

    public async Task<bool> AddStudentToGroupAsync(StudentGroups studentGroup)
    {
        _context.StudentGroups.Add(studentGroup);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<List<StudentGroups>> GetStudentsInGroupAsync(int groupId)
    {
        return await _context.StudentGroups
            .Include(sg => sg.Student)
            .Where(sg => sg.GroupId == groupId)
            .ToListAsync();
    }

    public async Task<bool> UpdateStatusAsync(int studentGroupId, string status)
    {
        var sg = await _context.StudentGroups.FirstOrDefaultAsync(x => x.Id == studentGroupId);
        if (sg != null)
        {
            sg.Status = status;
        }
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> RemoveStudentFromGroupAsync(int studentGroupId)
    {
        var sg = await _context.StudentGroups.FirstOrDefaultAsync(x => x.Id == studentGroupId);
        if (sg != null)
        {
            _context.StudentGroups.Remove(sg);
        }
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }
}