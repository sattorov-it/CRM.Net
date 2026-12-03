using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface IStudentRepository
{
    Task<bool> AddStudentAsync(Students student);
    Task<bool> UpdateStudentAsync(Students student);
    Task<bool> DeleteStudentAsync(int id);
    Task<Students> GetStudentAsync(int id);
    Task<(List<Students> Students, int TotalRecords)> GetStudentsAsync(StudentFilter filter);
    Task<int> GetAmountOfStudentsAsync(StudentFilter filter);
    Task<List<Students>> GetStudentsWithGroupsAsync();
    Task<List<Students>> GetStudentsWithoutGroupsAsync();
    Task<List<Students>> GetDroppedOutStudentsAsync();
    Task<List<Students>> GetGraduatedStudentsAsync();
}