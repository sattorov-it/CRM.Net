using Application.DTOs;
using Application.Responses;
using Domain.Filters;
namespace Application.Interfaces;

public interface IMentorService
{
    Task<ApiResponse<bool>> AddMentorAsync(CreateMentorDto dto);
    Task<ApiResponse<bool>> UpdateMentorAsync(UpdateMentorDto dto);
    Task<ApiResponse<bool>> DeleteMentorAsync(int mentorId);
    Task<ApiResponse<GetMentorDto>> GetMentorAsync(int mentorId);
    Task<PagedResponse<List<GetMentorDto>>> GetAllMentorsAsync(MentorFilter? filter);
    Task<ApiResponse<int>> GetAmountOfMentorsAsync(MentorFilter filter);

    Task<ApiResponse<GetMentorStudentsCountDto>> GetMentorWithMostStudentsAsync();
    Task<ApiResponse<List<GetMentorCoursesCountDto>>> GetMentorsWithMultipleCoursesAsync();
}