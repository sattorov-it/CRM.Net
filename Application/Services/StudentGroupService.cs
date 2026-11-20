using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class StudentGroupService(IStudentGroupRepository studentGroupRepository) : IStudentGroupService
{
    private IStudentGroupRepository repository = studentGroupRepository;

    public async Task<ApiResponse<bool>> AddStudentToGroupAsync(CreateStudentGroupDto dto)
    {
        var studentGroup = new StudentGroups()
        {
            StudentId = dto.StudentId,
            GroupId = dto.GroupId,
            Status = dto.Status
        };
        var res = await repository.AddStudentToGroupAsync(studentGroup);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not added.", res);
    }

    public async Task<ApiResponse<List<GetStudentInGroupDto>>> GetStudentsInGroupAsync(int groupId)
    {
        var studentGroups = await repository.GetStudentsInGroupAsync(groupId);
        var res = studentGroups.Select(v => new GetStudentInGroupDto()
        {
            StudentGroupId = v.Id,
            StudentId = v.StudentId,
            FullName = v.Student.FullName,
            Status = v.Status
        }).ToList();
        return new ApiResponse<List<GetStudentInGroupDto>>(HttpStatusCode.OK, "Students in group.", res);
    }

    public async Task<ApiResponse<bool>> UpdateStatusAsync(int studentGroupId, string status)
    {
        var res = await repository.UpdateStatusAsync(studentGroupId, status);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Updated!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not updated.", res);
    }

    public async Task<ApiResponse<bool>> RemoveStudentFromGroupAsync(int studentGroupId)
    {
        var res = await repository.RemoveStudentFromGroupAsync(studentGroupId);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Removed!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not removed.", res);
    }
}