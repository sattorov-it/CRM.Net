using Application.DTOs;
using Application.Responses;
namespace Application.Interfaces;

public interface IGroupService
{
    Task<ApiResponse<bool>> AddGroupAsync(CreateGroupDto dto);
    Task<ApiResponse<bool>> UpdateGroupAsync(UpdateGroupDto dto);
    Task<ApiResponse<bool>> DeleteGroupAsync(int groupId);
    Task<ApiResponse<GetGroupDto>> GetGroupAsync(int groupId);
    Task<ApiResponse<List<GetGroupDto>>> GetAllGroupsAsync();

    Task<ApiResponse<List<GetGroupStudentsCountDto>>> GetStudentsPerGroupAsync();
    Task<ApiResponse<List<GetGroupDto>>> GetEmptyGroupsAsync();
}