using Application.DTOs;
using Application.Responses;
using Domain.Filters;
namespace Application.Interfaces;

public interface IStudentService
{
    Task<ApiResponse<bool>> AddStudentAsync(CreateStudentDto dto);
    Task<ApiResponse<bool>> UpdateStudentAsync(UpdateStudentDto dto);
    Task<ApiResponse<bool>> DeleteStudentAsync(int studentId);
    Task<ApiResponse<GetStudentDto>> GetStudentAsync(int studentId);
    Task<PagedResponse<List<GetStudentDto>>> GetAllStudentsAsync(StudentFilter? filter);
    Task<ApiResponse<int>> GetAmountOfStudentsAsync(StudentFilter filter);

    Task<ApiResponse<List<GetStudentWithGroupDto>>> GetStudentsWithGroupsAsync();
    Task<ApiResponse<List<GetStudentDto>>> GetStudentsWithoutGroupsAsync();
    Task<ApiResponse<List<GetStudentDto>>> GetDroppedOutStudentsAsync();
    Task<ApiResponse<List<GetStudentDto>>> GetGraduatedStudentsAsync();
}