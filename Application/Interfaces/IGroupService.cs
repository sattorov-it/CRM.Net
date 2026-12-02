using Application.DTOs;
using Application.Responses;
using Domain.Filters;
namespace Application.Interfaces;

public interface IGroupService
{
    Task<ApiResponse<bool>> AddGroupAsync(CreateGroupDto dto);
    Task<ApiResponse<bool>> UpdateGroupAsync(UpdateGroupDto dto);
    Task<ApiResponse<bool>> DeleteGroupAsync(int id);
    Task<ApiResponse<GetGroupDto>> GetGroupAsync(int id);
    Task<PagedResponse<List<GetGroupDto>>> GetAllGroupsAsync(GroupFilter? filter);
    Task<ApiResponse<int>> GetAmountOfGroupsAsync(GroupFilter filter);

    Task<ApiResponse<List<GetGroupStudentsCountDto>>> GetStudentsPerGroupAsync();
    Task<ApiResponse<List<GetGroupDto>>> GetEmptyGroupsAsync();
}