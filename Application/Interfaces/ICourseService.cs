using Application.DTOs;
using Application.Responses;
namespace Application.Interfaces;

public interface ICourseService
{
    Task<ApiResponse<bool>> AddCourseAsync(CreateCourseDto dto);
    Task<ApiResponse<bool>> UpdateCourseAsync(UpdateCourseDto dto);
    Task<ApiResponse<bool>> DeleteCourseAsync(int courseId);
    Task<ApiResponse<GetCourseDto>> GetCourseAsync(int courseId);
    Task<ApiResponse<List<GetCourseDto>>> GetAllCoursesAsync();

    Task<ApiResponse<List<GetCourseStudentsCountDto>>> GetStudentsPerCourseAsync();
    Task<ApiResponse<GetCourseStudentsCountDto>> GetMostPopularCourseAsync();
    Task<ApiResponse<List<GetCourseStudentsCountDto>>> GetLeastPopularCoursesAsync();
    Task<ApiResponse<List<GetCourseStudentsCountDto>>> GetTopThreeCoursesAsync();
}