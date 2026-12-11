using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Asp.Versioning;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.V2;
[Authorize]
[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class GroupsController(IGroupService groupService) : ControllerBase
{
    private IGroupService service = groupService;

    [HttpGet]
    public async Task<PagedResponse<List<GetGroupDto>>> GetGroups([FromQuery] GroupFilter filter)
    {
        return await service.GetGroupsAsync(filter);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<GetGroupDto>> GetGroup(int id)
    {
        return await service.GetGroupAsync(id);
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPost]
    public async Task<ApiResponse<bool>> AddGroup(CreateGroupDto dto)
    {
        return await service.AddGroupAsync(dto);
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPut]
    public async Task<ApiResponse<bool>> UpdateGroup(UpdateGroupDto dto)
    {
        return await service.UpdateGroupAsync(dto);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete]
    public async Task<ApiResponse<bool>> DeleteGroup(int id)
    {
        return await service.DeleteGroupAsync(id);
    }

    [HttpGet("amount")]
    public async Task<ApiResponse<int>> GetAmountOfGroups([FromQuery] GroupFilter filter)
    {
        return await service.GetAmountOfGroupsAsync(filter);
    }

    [HttpGet("students-per-group")]
    public async Task<ApiResponse<List<GetGroupStudentsCountDto>>> GetStudentsPerGroup()
    {
        return await service.GetStudentsPerGroupAsync();
    }

    [HttpGet("empty")]
    public async Task<ApiResponse<List<GetGroupDto>>> GetEmptyGroups()
    {
        return await service.GetEmptyGroupsAsync();
    }
}