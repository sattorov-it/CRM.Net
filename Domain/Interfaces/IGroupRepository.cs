using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface IGroupRepository
{
    Task<bool> AddGroupAsync(Groups group);
    Task<bool> UpdateGroupAsync(Groups group);
    Task<bool> DeleteGroupAsync(int id);
    Task<Groups> GetGroupAsync(int id);
    Task<(List<Groups> Groups, int TotalRecords)> GetGroupsAsync(GroupFilter filter);
    Task<int> GetAmountOfGroupsAsync(GroupFilter filter);
    Task<List<Groups>> GetStudentsPerGroupAsync();
    Task<List<Groups>> GetEmptyGroupsAsync();
}