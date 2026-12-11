using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class StudentService(IStudentRepository studentRepository, IMemoryCache memoryCache) : IStudentService
{
    private IStudentRepository repository = studentRepository;
    private IMemoryCache cache = memoryCache;

    public async Task<ApiResponse<bool>> AddStudentAsync(CreateStudentDto dto)
    {
        var student = new Students()
        {
            FullName = dto.FullName,
            Email = dto.Email,
            Phone = dto.Phone,
            EnrollmentDate = dto.EnrollmentDate
        };
        var res = await repository.AddStudentAsync(student);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not added.", res);
    }

    public async Task<ApiResponse<bool>> UpdateStudentAsync(UpdateStudentDto dto)
    {
        var student = new Students()
        {
            Id = dto.Id,
            FullName = dto.FullName,
            Email = dto.Email,
            Phone = dto.Phone,
            EnrollmentDate = dto.EnrollmentDate
        };
        var res = await repository.UpdateStudentAsync(student);
        cache.Remove($"student:{dto.Id}");
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Updated!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not updated.", res);
    }

    public async Task<ApiResponse<bool>> DeleteStudentAsync(int id)
    {
        var res = await repository.DeleteStudentAsync(id);
        cache.Remove($"student:{id}");
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not deleted.", res);
    }

    public async Task<ApiResponse<GetStudentDto>> GetStudentAsync(int id)
    {
        var key = $"student:{id}";

        if (!cache.TryGetValue(key, out GetStudentDto? dto))
        {
            var res = await repository.GetStudentAsync(id);
            if (res == null)
                return new ApiResponse<GetStudentDto>(HttpStatusCode.NotFound, "No student with given id.");

            dto = new GetStudentDto()
            {
                Id = res.Id,
                FullName = res.FullName,
                Email = res.Email,
                Phone = res.Phone,
                EnrollmentDate = res.EnrollmentDate
            };

            cache.Set(key, dto, new MemoryCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromMinutes(2),
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30),
                Priority = CacheItemPriority.High
            });
        }

        return new ApiResponse<GetStudentDto>(HttpStatusCode.OK, "Student with given id.", dto!);
    }

    public async Task<PagedResponse<List<GetStudentDto>>> GetStudentsAsync(StudentFilter? filter)
    {
        filter ??= new StudentFilter();
        filter.Page = Math.Max(1, filter.Page);
        filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);

        var (students, totalRecords) = await repository.GetStudentsAsync(filter);
        var res = students.Select(v => new GetStudentDto()
        {
            Id = v.Id,
            FullName = v.FullName,
            Email = v.Email,
            Phone = v.Phone,
            EnrollmentDate = v.EnrollmentDate
        }).ToList();
        var totalPages = (int)Math.Ceiling(totalRecords / (double)filter.PageSize);
        return new PagedResponse<List<GetStudentDto>>()
        {
            Data = res,
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalRecords = totalRecords,
            TotalPages = totalPages
        };
    }

    public async Task<ApiResponse<int>> GetAmountOfStudentsAsync(StudentFilter filter)
    {
        var res = await repository.GetAmountOfStudentsAsync(filter);
        return new ApiResponse<int>(HttpStatusCode.OK, "Amount of students.", res);
    }

    public async Task<ApiResponse<List<GetStudentWithGroupDto>>> GetStudentsWithGroupsAsync()
    {
        var students = await repository.GetStudentsWithGroupsAsync();
        var res = students.SelectMany(v => v.StudentGroups.Select(sg => new GetStudentWithGroupDto()
        {
            StudentId = v.Id,
            FullName = v.FullName,
            GroupName = sg.Group.GroupName
        })).ToList();
        return new ApiResponse<List<GetStudentWithGroupDto>>(HttpStatusCode.OK, "Students with groups.", res);
    }

    public async Task<ApiResponse<List<GetStudentDto>>> GetStudentsWithoutGroupsAsync()
    {
        var students = await repository.GetStudentsWithoutGroupsAsync();
        var res = students.Select(v => new GetStudentDto()
        {
            Id = v.Id,
            FullName = v.FullName,
            Email = v.Email,
            Phone = v.Phone,
            EnrollmentDate = v.EnrollmentDate
        }).ToList();
        return new ApiResponse<List<GetStudentDto>>(HttpStatusCode.OK, "Students without groups.", res);
    }

    public async Task<ApiResponse<List<GetStudentDto>>> GetDroppedOutStudentsAsync()
    {
        var students = await repository.GetDroppedOutStudentsAsync();
        var res = students.Select(v => new GetStudentDto()
        {
            Id = v.Id,
            FullName = v.FullName,
            Email = v.Email,
            Phone = v.Phone,
            EnrollmentDate = v.EnrollmentDate
        }).ToList();
        return new ApiResponse<List<GetStudentDto>>(HttpStatusCode.OK, "Dropped out students.", res);
    }

    public async Task<ApiResponse<List<GetStudentDto>>> GetGraduatedStudentsAsync()
    {
        var students = await repository.GetGraduatedStudentsAsync();
        var res = students.Select(v => new GetStudentDto()
        {
            Id = v.Id,
            FullName = v.FullName,
            Email = v.Email,
            Phone = v.Phone,
            EnrollmentDate = v.EnrollmentDate
        }).ToList();
        return new ApiResponse<List<GetStudentDto>>(HttpStatusCode.OK, "Graduated students.", res);
    }
}