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
public class MentorsController(IMentorService mentorService) : ControllerBase
{
    private IMentorService service = mentorService;

    [HttpGet]
    public async Task<PagedResponse<List<GetMentorDto>>> GetMentors([FromQuery] MentorFilter filter)
    {
        return await service.GetMentorsAsync(filter);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<GetMentorDto>> GetMentor(int id)
    {
        return await service.GetMentorAsync(id);
    }

    [HttpPost]
    public async Task<ApiResponse<bool>> AddMentor(CreateMentorDto dto)
    {
        return await service.AddMentorAsync(dto);
    }

    [HttpPut]
    public async Task<ApiResponse<bool>> UpdateMentor(UpdateMentorDto dto)
    {
        return await service.UpdateMentorAsync(dto);
    }

    [HttpDelete]
    public async Task<ApiResponse<bool>> DeleteMentor(int id)
    {
        return await service.DeleteMentorAsync(id);
    }

    [HttpGet("amount")]
    public async Task<ApiResponse<int>> GetAmountOfMentors([FromQuery] MentorFilter filter)
    {
        return await service.GetAmountOfMentorsAsync(filter);
    }

    [HttpGet("most-students")]
    public async Task<ApiResponse<GetMentorStudentsCountDto>> GetMentorWithMostStudents()
    {
        return await service.GetMentorWithMostStudentsAsync();
    }

    [HttpGet("multiple-courses")]
    public async Task<ApiResponse<List<GetMentorCoursesCountDto>>> GetMentorsWithMultipleCourses()
    {
        return await service.GetMentorsWithMultipleCoursesAsync();
    }
}