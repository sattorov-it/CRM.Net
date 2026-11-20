using Application.DTOs;
using Application.Responses;
namespace Application.Interfaces;

public interface IMentorService
{
    Task<ApiResponse<bool>> AddMentorAsync(CreateMentorDto dto);
    Task<ApiResponse<bool>> UpdateMentorAsync(UpdateMentorDto dto);
    Task<ApiResponse<bool>> DeleteMentorAsync(int mentorId);
    Task<ApiResponse<GetMentorDto>> GetMentorAsync(int mentorId);
    Task<ApiResponse<List<GetMentorDto>>> GetAllMentorsAsync();

    Task<ApiResponse<GetMentorStudentsCountDto>> GetMentorWithMostStudentsAsync();
    Task<ApiResponse<List<GetMentorCoursesCountDto>>> GetMentorsWithMultipleCoursesAsync();
}