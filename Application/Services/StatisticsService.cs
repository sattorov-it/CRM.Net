using System.Net;
using Application.Interfaces;
using Application.Responses;
using Domain.Interfaces;

namespace Application.Services;

public class StatisticsService(IStatisticsRepository statisticsRepository) : IStatisticsService
{
    private IStatisticsRepository repository = statisticsRepository;

    public async Task<ApiResponse<int>> GetTotalStudentsCountAsync()
    {
        var res = await repository.GetTotalStudentsCountAsync();
        return new ApiResponse<int>(HttpStatusCode.OK, "Total students count.", res);
    }

    public async Task<ApiResponse<int>> GetTotalGroupsCountAsync()
    {
        var res = await repository.GetTotalGroupsCountAsync();
        return new ApiResponse<int>(HttpStatusCode.OK, "Total groups count.", res);
    }

    public async Task<ApiResponse<int>> GetTotalCoursesCountAsync()
    {
        var res = await repository.GetTotalCoursesCountAsync();
        return new ApiResponse<int>(HttpStatusCode.OK, "Total courses count.", res);
    }

    public async Task<ApiResponse<int>> GetTotalMentorsCountAsync()
    {
        var res = await repository.GetTotalMentorsCountAsync();
        return new ApiResponse<int>(HttpStatusCode.OK, "Total mentors count.", res);
    }

    public async Task<ApiResponse<List<DateOnly>>> GetAllStartDatesAsync()
    {
        var res = await repository.GetAllStartDatesAsync();
        return new ApiResponse<List<DateOnly>>(HttpStatusCode.OK, "All start dates.", res);
    }
}