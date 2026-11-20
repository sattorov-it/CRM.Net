using Application.DTOs;
using Application.Responses;
namespace Application.Interfaces;

public interface IStudentGroupService
{
    Task<ApiResponse<bool>> AddStudentToGroupAsync(CreateStudentGroupDto dto);
    Task<ApiResponse<List<GetStudentInGroupDto>>> GetStudentsInGroupAsync(int groupId);
    Task<ApiResponse<bool>> UpdateStatusAsync(int studentGroupId, string status);
    Task<ApiResponse<bool>> RemoveStudentFromGroupAsync(int studentGroupId);
}