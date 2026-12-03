using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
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

    [HttpPost]
    public async Task<ApiResponse<bool>> AddGroup(CreateGroupDto dto)
    {
        return await service.AddGroupAsync(dto);
    }

    [HttpPut]
    public async Task<ApiResponse<bool>> UpdateGroup(UpdateGroupDto dto)
    {
        return await service.UpdateGroupAsync(dto);
    }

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