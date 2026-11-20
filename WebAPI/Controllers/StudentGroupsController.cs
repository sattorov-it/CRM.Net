using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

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
    public async Task<ApiResponse<bool>> UpdateStatus(int studentGroupId, string status)
    {
        return await service.UpdateStatusAsync(studentGroupId, status);
    }

    [HttpDelete]
    public async Task<ApiResponse<bool>> RemoveStudentFromGroup(int studentGroupId)
    {
        return await service.RemoveStudentFromGroupAsync(studentGroupId);
    }
}