using Application.DTOs;
using Application.Responses;
using Domain.Filters;
namespace Application.Interfaces;

public interface IStudentService
{
    Task<ApiResponse<bool>> AddStudentAsync(CreateStudentDto dto);
    Task<ApiResponse<bool>> UpdateStudentAsync(UpdateStudentDto dto);
    Task<ApiResponse<bool>> DeleteStudentAsync(int id);
    Task<ApiResponse<GetStudentDto>> GetStudentAsync(int id);
    Task<PagedResponse<List<GetStudentDto>>> GetStudentsAsync(StudentFilter? filter);
    Task<ApiResponse<int>> GetAmountOfStudentsAsync(StudentFilter filter);
    Task<ApiResponse<List<GetStudentWithGroupDto>>> GetStudentsWithGroupsAsync();
    Task<ApiResponse<List<GetStudentDto>>> GetStudentsWithoutGroupsAsync();
    Task<ApiResponse<List<GetStudentDto>>> GetDroppedOutStudentsAsync();
    Task<ApiResponse<List<GetStudentDto>>> GetGraduatedStudentsAsync();
}