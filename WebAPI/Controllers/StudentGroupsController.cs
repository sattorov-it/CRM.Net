using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class StudentGroupsController(IStudentGroupService studentGroupService) : ControllerBase
{
    private IStudentGroupService service = studentGroupService;

    [HttpGet("by-group/{groupId:int}")]
    public async Task<ApiResponse<List<GetStudentInGroupDto>>> GetStudentsInGroup(int groupId)
    {
        return await service.GetStudentsInGroupAsync(groupId);
    }

    [HttpPost]
    public async Task<ApiResponse<bool>> AddStudentToGroup(CreateStudentGroupDto dto)
    {
        return await service.AddStudentToGroupAsync(dto);
    }

    [HttpPut("status")]
    public async Task<ApiResponse<bool>> UpdateStatus(int id, string status)
    {
        return await service.UpdateStatusAsync(id, status);
    }

    [HttpDelete]
    public async Task<ApiResponse<bool>> RemoveStudentFromGroup(int id)
    {
        return await service.RemoveStudentFromGroupAsync(id);
    }
}