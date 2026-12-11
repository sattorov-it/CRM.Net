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
public class CoursesController(ICourseService courseService) : ControllerBase
{
    private ICourseService service = courseService;

    [HttpGet]
    public async Task<PagedResponse<List<GetCourseDto>>> GetCourses([FromQuery] CourseFilter filter)
    {
        return await service.GetCoursesAsync(filter);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<GetCourseDto>> GetCourse(int id)
    {
        return await service.GetCourseAsync(id);
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPost]
    public async Task<ApiResponse<bool>> AddCourse(CreateCourseDto dto)
    {
        return await service.AddCourseAsync(dto);
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPut]
    public async Task<ApiResponse<bool>> UpdateCourse(UpdateCourseDto dto)
    {
        return await service.UpdateCourseAsync(dto);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete]
    public async Task<ApiResponse<bool>> DeleteCourse(int id)
    {
        return await service.DeleteCourseAsync(id);
    }

    [HttpGet("amount")]
    public async Task<ApiResponse<int>> GetAmountOfCourses([FromQuery] CourseFilter filter)
    {
        return await service.GetAmountOfCoursesAsync(filter);
    }

    [HttpGet("students-per-course")]
    public async Task<ApiResponse<List<GetCourseStudentsCountDto>>> GetStudentsPerCourse()
    {
        return await service.GetStudentsPerCourseAsync();
    }

    [HttpGet("most-popular")]
    public async Task<ApiResponse<GetCourseStudentsCountDto>> GetMostPopularCourse()
    {
        return await service.GetMostPopularCourseAsync();
    }

    [HttpGet("least-popular")]
    public async Task<ApiResponse<List<GetCourseStudentsCountDto>>> GetLeastPopularCourses()
    {
        return await service.GetLeastPopularCoursesAsync();
    }

    [HttpGet("top-three")]
    public async Task<ApiResponse<List<GetCourseStudentsCountDto>>> GetTopThreeCourses()
    {
        return await service.GetTopThreeCoursesAsync();
    }
}