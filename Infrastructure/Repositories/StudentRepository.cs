using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class StudentRepository(ApplicationDbContext appDbContext) : IStudentRepository
{
    private readonly ApplicationDbContext _context = appDbContext;

    public async Task<bool> AddStudentAsync(Students student)
    {
        _context.Students.Add(student);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> UpdateStudentAsync(Students student)
    {
        var s = await _context.Students.FirstOrDefaultAsync(x => x.Id == student.Id);
        if (s != null)
        {
            s.FullName = student.FullName;
            s.Email = student.Email;
            s.Phone = student.Phone;
            s.EnrollmentDate = student.EnrollmentDate;
        }
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeleteStudentAsync(int studentId)
    {
        var student = await _context.Students
            .Include(x => x.StudentGroups)
            .FirstOrDefaultAsync(x => x.Id == studentId);
        if (student == null || student.StudentGroups.Count > 0)
        {
            return false;
        }
        _context.Students.Remove(student);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<Students?> GetStudentAsync(int studentId)
    {
        return await _context.Students.FirstOrDefaultAsync(x => x.Id == studentId);
    }

    public async Task<List<Students>> GetStudentsAsync()
    {
        return await _context.Students.OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<List<Students>> GetStudentsWithGroupsAsync()
    {
        return await _context.Students
            .Include(s => s.StudentGroups)
            .ThenInclude(sg => sg.Group)
            .Where(s => s.StudentGroups.Any())
            .OrderBy(s => s.Id)
            .ToListAsync();
    }

    public async Task<List<Students>> GetStudentsWithoutGroupsAsync()
    {
        return await _context.Students
            .Where(s => !s.StudentGroups.Any())
            .ToListAsync();
    }

    public async Task<List<Students>> GetDroppedOutStudentsAsync()
    {
        return await _context.Students
            .Where(s => s.StudentGroups.Any(sg => sg.Status == "Отчислен"))
            .ToListAsync();
    }

    public async Task<List<Students>> GetGraduatedStudentsAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        return await _context.Students
            .Where(s => s.StudentGroups.Any(sg => sg.Group.EndDate < today))
            .ToListAsync();
    }
}