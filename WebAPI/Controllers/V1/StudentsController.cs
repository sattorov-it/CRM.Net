using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Asp.Versioning;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.V1;
[Authorize]
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class StudentsController(IStudentService studentService) : ControllerBase
{
    private IStudentService service = studentService;

    [HttpGet]
    public async Task<PagedResponse<List<GetStudentDto>>> GetStudents([FromQuery] StudentFilter filter)
    {
        return await service.GetStudentsAsync(filter);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<GetStudentDto>> GetStudent(int id)
    {
        return await service.GetStudentAsync(id);
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPost]
    public async Task<ApiResponse<bool>> AddStudent(CreateStudentDto dto)
    {
        return await service.AddStudentAsync(dto);
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPut]
    public async Task<ApiResponse<bool>> UpdateStudent(UpdateStudentDto dto)
    {
        return await service.UpdateStudentAsync(dto);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete]
    public async Task<ApiResponse<bool>> DeleteStudent(int id)
    {
        return await service.DeleteStudentAsync(id);
    }

    [HttpGet("amount")]
    public async Task<ApiResponse<int>> GetAmountOfStudents([FromQuery] StudentFilter filter)
    {
        return await service.GetAmountOfStudentsAsync(filter);
    }

    [HttpGet("with-groups")]
    public async Task<ApiResponse<List<GetStudentWithGroupDto>>> GetStudentsWithGroups()
    {
        return await service.GetStudentsWithGroupsAsync();
    }

    [HttpGet("without-groups")]
    public async Task<ApiResponse<List<GetStudentDto>>> GetStudentsWithoutGroups()
    {
        return await service.GetStudentsWithoutGroupsAsync();
    }

    [HttpGet("dropped-out")]
    public async Task<ApiResponse<List<GetStudentDto>>> GetDroppedOutStudents()
    {
        return await service.GetDroppedOutStudentsAsync();
    }

    [HttpGet("graduated")]
    public async Task<ApiResponse<List<GetStudentDto>>> GetGraduatedStudents()
    {
        return await service.GetGraduatedStudentsAsync();
    }
}