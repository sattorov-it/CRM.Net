using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class MentorService(IMentorRepository mentorRepository, IMemoryCache memoryCache) : IMentorService
{
    private IMentorRepository repository = mentorRepository;
    private IMemoryCache cache = memoryCache;

    public async Task<ApiResponse<bool>> AddMentorAsync(CreateMentorDto dto)
    {
        var mentor = new Mentors()
        {
            FullName = dto.FullName,
            Email = dto.Email,
            Phone = dto.Phone,
            Specialization = dto.Specialization
        };
        var res = await repository.AddMentorAsync(mentor);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not added.", res);
    }

    public async Task<ApiResponse<bool>> UpdateMentorAsync(UpdateMentorDto dto)
    {
        var mentor = new Mentors()
        {
            Id = dto.Id,
            FullName = dto.FullName,
            Email = dto.Email,
            Phone = dto.Phone,
            Specialization = dto.Specialization
        };
        var res = await repository.UpdateMentorAsync(mentor);
        cache.Remove($"mentor:{dto.Id}");
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Updated!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not updated.", res);
    }

    public async Task<ApiResponse<bool>> DeleteMentorAsync(int id)
    {
        var res = await repository.DeleteMentorAsync(id);
        cache.Remove($"mentor:{id}");
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not deleted.", res);
    }

    public async Task<ApiResponse<GetMentorDto>> GetMentorAsync(int id)
    {
        var key = $"mentor:{id}";

        if (!cache.TryGetValue(key, out GetMentorDto? dto))
        {
            var res = await repository.GetMentorAsync(id);
            if (res == null)
                return new ApiResponse<GetMentorDto>(HttpStatusCode.NotFound, "No mentor with given id.");

            dto = new GetMentorDto()
            {
                Id = res.Id,
                FullName = res.FullName,
                Email = res.Email,
                Phone = res.Phone,
                Specialization = res.Specialization
            };

            cache.Set(key, dto, new MemoryCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromMinutes(2),
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30),
                Priority = CacheItemPriority.High
            });
        }

        return new ApiResponse<GetMentorDto>(HttpStatusCode.OK, "Mentor with given id.", dto!);
    }

    public async Task<PagedResponse<List<GetMentorDto>>> GetMentorsAsync(MentorFilter? filter)
    {
        filter ??= new MentorFilter();
        filter.Page = Math.Max(1, filter.Page);
        filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);

        var (mentors, totalRecords) = await repository.GetMentorsAsync(filter);
        var res = mentors.Select(v => new GetMentorDto()
        {
            Id = v.Id,
            FullName = v.FullName,
            Email = v.Email,
            Phone = v.Phone,
            Specialization = v.Specialization
        }).ToList();
        var totalPages = (int)Math.Ceiling(totalRecords / (double)filter.PageSize);
        return new PagedResponse<List<GetMentorDto>>()
        {
            Data = res,
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalRecords = totalRecords,
            TotalPages = totalPages
        };
    }

    public async Task<ApiResponse<int>> GetAmountOfMentorsAsync(MentorFilter filter)
    {
        var res = await repository.GetAmountOfMentorsAsync(filter);
        return new ApiResponse<int>(HttpStatusCode.OK, "Amount of mentors.", res);
    }

    public async Task<ApiResponse<GetMentorStudentsCountDto>> GetMentorWithMostStudentsAsync()
    {
        var res = await repository.GetMentorWithMostStudentsAsync();
        return res != null
        ? new ApiResponse<GetMentorStudentsCountDto>(HttpStatusCode.OK, "Mentor with most students.", new GetMentorStudentsCountDto()
        {
            FullName = res.FullName,
            StudentsCount = res.Groups.SelectMany(g => g.StudentGroups).Count()
        })
        : new ApiResponse<GetMentorStudentsCountDto>(HttpStatusCode.NotFound, "No mentors with students.");
    }

    public async Task<ApiResponse<List<GetMentorCoursesCountDto>>> GetMentorsWithMultipleCoursesAsync()
    {
        var mentors = await repository.GetMentorsWithMultipleCoursesAsync();
        var res = mentors.Select(v => new GetMentorCoursesCountDto()
        {
            FullName = v.FullName,
            CoursesCount = v.Groups.Select(g => g.CourseId).Distinct().Count()
        }).ToList();
        return new ApiResponse<List<GetMentorCoursesCountDto>>(HttpStatusCode.OK, "Mentors with multiple courses.", res);
    }
}