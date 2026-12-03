using Application.DTOs;
using Application.Responses;
using Domain.Filters;
namespace Application.Interfaces;

public interface IMentorService
{
    Task<ApiResponse<bool>> AddMentorAsync(CreateMentorDto dto);
    Task<ApiResponse<bool>> UpdateMentorAsync(UpdateMentorDto dto);
    Task<ApiResponse<bool>> DeleteMentorAsync(int id);
    Task<ApiResponse<GetMentorDto>> GetMentorAsync(int id);
    Task<PagedResponse<List<GetMentorDto>>> GetMentorsAsync(MentorFilter? filter);
    Task<ApiResponse<int>> GetAmountOfMentorsAsync(MentorFilter filter);
    Task<ApiResponse<GetMentorStudentsCountDto>> GetMentorWithMostStudentsAsync();
    Task<ApiResponse<List<GetMentorCoursesCountDto>>> GetMentorsWithMultipleCoursesAsync();
}