using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.V1;
[Authorize]
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class StudentGroupsController(IStudentGroupService studentGroupService) : ControllerBase
{
    private IStudentGroupService service = studentGroupService;

    [HttpGet("by-group/{groupId:int}")]
    public async Task<ApiResponse<List<GetStudentInGroupDto>>> GetStudentsInGroup(int groupId)
    {
        return await service.GetStudentsInGroupAsync(groupId);
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPost]
    public async Task<ApiResponse<bool>> AddStudentToGroup(CreateStudentGroupDto dto)
    {
        return await service.AddStudentToGroupAsync(dto);
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPut("status")]
    public async Task<ApiResponse<bool>> UpdateStatus(int id, string status)
    {
        return await service.UpdateStatusAsync(id, status);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete]
    public async Task<ApiResponse<bool>> RemoveStudentFromGroup(int id)
    {
        return await service.RemoveStudentFromGroupAsync(id);
    }
}