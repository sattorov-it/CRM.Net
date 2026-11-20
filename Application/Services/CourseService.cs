using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class CourseService(ICourseRepository courseRepository) : ICourseService
{
    private ICourseRepository repository = courseRepository;

    public async Task<ApiResponse<bool>> AddCourseAsync(CreateCourseDto dto)
    {
        var course = new Course()
        {
            Title = dto.Title,
            Description = dto.Description,
            DurationWeeks = dto.DurationWeeks
        };
        var res = await repository.AddCourseAsync(course);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not added.", res);
    }

    public async Task<ApiResponse<bool>> UpdateCourseAsync(UpdateCourseDto dto)
    {
        var course = new Course()
        {
            Id = dto.Id,
            Title = dto.Title,
            Description = dto.Description,
            DurationWeeks = dto.DurationWeeks
        };
        var res = await repository.UpdateCourseAsync(course);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Updated!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not updated.", res);
    }

    public async Task<ApiResponse<bool>> DeleteCourseAsync(int courseId)
    {
        var res = await repository.DeleteCourseAsync(courseId);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not deleted.", res);
    }

    public async Task<ApiResponse<GetCourseDto>> GetCourseAsync(int courseId)
    {
        var res = await repository.GetCourseAsync(courseId);
        return res != null
        ? new ApiResponse<GetCourseDto>(HttpStatusCode.OK, "Course with given id.", new GetCourseDto()
        {
            Id = res.Id,
            Title = res.Title,
            Description = res.Description,
            DurationWeeks = res.DurationWeeks
        })
        : new ApiResponse<GetCourseDto>(HttpStatusCode.NotFound, "No course with given id.");
    }

    public async Task<ApiResponse<List<GetCourseDto>>> GetAllCoursesAsync()
    {
        var courses = await repository.GetCoursesAsync();
        var res = courses.Select(v => new GetCourseDto()
        {
            Id = v.Id,
            Title = v.Title,
            Description = v.Description,
            DurationWeeks = v.DurationWeeks
        }).ToList();
        return new ApiResponse<List<GetCourseDto>>(HttpStatusCode.OK, "List of courses.", res);
    }

    public async Task<ApiResponse<List<GetCourseStudentsCountDto>>> GetStudentsPerCourseAsync()
    {
        var courses = await repository.GetStudentsPerCourseAsync();
        var res = courses.Select(v => new GetCourseStudentsCountDto()
        {
            Title = v.Title,
            StudentsCount = v.Groups.SelectMany(g => g.StudentGroups).Select(sg => sg.StudentId).Distinct().Count()
        }).ToList();
        return new ApiResponse<List<GetCourseStudentsCountDto>>(HttpStatusCode.OK, "Students per course.", res);
    }

    public async Task<ApiResponse<GetCourseStudentsCountDto>> GetMostPopularCourseAsync()
    {
        var res = await repository.GetMostPopularCourseAsync();
        return res != null
        ? new ApiResponse<GetCourseStudentsCountDto>(HttpStatusCode.OK, "Most popular course.", new GetCourseStudentsCountDto()
        {
            Title = res.Title,
            StudentsCount = res.Groups.SelectMany(g => g.StudentGroups).Select(sg => sg.StudentId).Distinct().Count()
        })
        : new ApiResponse<GetCourseStudentsCountDto>(HttpStatusCode.NotFound, "No courses.");
    }

    public async Task<ApiResponse<List<GetCourseStudentsCountDto>>> GetLeastPopularCoursesAsync()
    {
        var courses = await repository.GetLeastPopularCoursesAsync();
        var res = courses.Select(v => new GetCourseStudentsCountDto()
        {
            Title = v.Title,
            StudentsCount = v.Groups.SelectMany(g => g.StudentGroups).Select(sg => sg.StudentId).Distinct().Count()
        }).ToList();
        return new ApiResponse<List<GetCourseStudentsCountDto>>(HttpStatusCode.OK, "Least popular courses.", res);
    }

    public async Task<ApiResponse<List<GetCourseStudentsCountDto>>> GetTopThreeCoursesAsync()
    {
        var courses = await repository.GetTopThreeCoursesAsync();
        var res = courses.Select(v => new GetCourseStudentsCountDto()
        {
            Title = v.Title,
            StudentsCount = v.Groups.SelectMany(g => g.StudentGroups).Select(sg => sg.StudentId).Distinct().Count()
        }).ToList();
        return new ApiResponse<List<GetCourseStudentsCountDto>>(HttpStatusCode.OK, "Top three courses.", res);
    }
}