using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class GroupService(IGroupRepository groupRepository, IMemoryCache memoryCache) : IGroupService
{
    private IGroupRepository repository = groupRepository;
    private IMemoryCache cache = memoryCache;

    public async Task<ApiResponse<bool>> AddGroupAsync(CreateGroupDto dto)
    {
        var group = new Groups()
        {
            GroupName = dto.GroupName,
            CourseId = dto.CourseId,
            MentorId = dto.MentorId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate
        };
        var res = await repository.AddGroupAsync(group);
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not added.", res);
    }

    public async Task<ApiResponse<bool>> UpdateGroupAsync(UpdateGroupDto dto)
    {
        var group = new Groups()
        {
            Id = dto.Id,
            GroupName = dto.GroupName,
            CourseId = dto.CourseId,
            MentorId = dto.MentorId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate
        };
        var res = await repository.UpdateGroupAsync(group);
        cache.Remove($"group:{dto.Id}");
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Updated!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not updated.", res);
    }

    public async Task<ApiResponse<bool>> DeleteGroupAsync(int id)
    {
        var res = await repository.DeleteGroupAsync(id);
        cache.Remove($"group:{id}");
        return res == true
        ? new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", res)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not deleted.", res);
    }

    public async Task<ApiResponse<GetGroupDto>> GetGroupAsync(int id)
    {
        var key = $"group:{id}";

        if (!cache.TryGetValue(key, out GetGroupDto? dto))
        {
            var res = await repository.GetGroupAsync(id);
            if (res == null)
                return new ApiResponse<GetGroupDto>(HttpStatusCode.NotFound, "No group with given id.");

            dto = new GetGroupDto()
            {
                Id = res.Id,
                GroupName = res.GroupName,
                CourseId = res.CourseId,
                MentorId = res.MentorId,
                StartDate = res.StartDate,
                EndDate = res.EndDate
            };

            cache.Set(key, dto, new MemoryCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromMinutes(2),
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30),
                Priority = CacheItemPriority.High
            });
        }

        return new ApiResponse<GetGroupDto>(HttpStatusCode.OK, "Group with given id.", dto!);
    }

    public async Task<PagedResponse<List<GetGroupDto>>> GetGroupsAsync(GroupFilter? filter)
    {
        filter ??= new GroupFilter();
        filter.Page = Math.Max(1, filter.Page);
        filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);

        var (groups, totalRecords) = await repository.GetGroupsAsync(filter);
        var res = groups.Select(v => new GetGroupDto()
        {
            Id = v.Id,
            GroupName = v.GroupName,
            CourseId = v.CourseId,
            MentorId = v.MentorId,
            StartDate = v.StartDate,
            EndDate = v.EndDate
        }).ToList();
        var totalPages = (int)Math.Ceiling(totalRecords / (double)filter.PageSize);
        return new PagedResponse<List<GetGroupDto>>()
        {
            Data = res,
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalRecords = totalRecords,
            TotalPages = totalPages
        };
    }

    public async Task<ApiResponse<int>> GetAmountOfGroupsAsync(GroupFilter filter)
    {
        var res = await repository.GetAmountOfGroupsAsync(filter);
        return new ApiResponse<int>(HttpStatusCode.OK, "Amount of groups.", res);
    }

    public async Task<ApiResponse<List<GetGroupStudentsCountDto>>> GetStudentsPerGroupAsync()
    {
        var groups = await repository.GetStudentsPerGroupAsync();
        var res = groups.Select(v => new GetGroupStudentsCountDto()
        {
            GroupName = v.GroupName,
            StudentsCount = v.StudentGroups.Count
        }).ToList();
        return new ApiResponse<List<GetGroupStudentsCountDto>>(HttpStatusCode.OK, "Students per group.", res);
    }

    public async Task<ApiResponse<List<GetGroupDto>>> GetEmptyGroupsAsync()
    {
        var groups = await repository.GetEmptyGroupsAsync();
        var res = groups.Select(v => new GetGroupDto()
        {
            Id = v.Id,
            GroupName = v.GroupName,
            CourseId = v.CourseId,
            MentorId = v.MentorId,
            StartDate = v.StartDate,
            EndDate = v.EndDate
        }).ToList();
        return new ApiResponse<List<GetGroupDto>>(HttpStatusCode.OK, "Empty groups.", res);
    }
}