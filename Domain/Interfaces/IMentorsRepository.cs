using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface IMentorRepository
{
    Task<bool> AddMentorAsync(Mentors mentor);
    Task<bool> UpdateMentorAsync(Mentors mentor);
    Task<bool> DeleteMentorAsync(int id);
    Task<Mentors> GetMentorAsync(int id);
    Task<(List<Mentors> Mentors, int TotalRecords)> GetMentorsAsync(MentorFilter filter);
    Task<int> GetAmountOfMentorsAsync(MentorFilter filter);
    Task<Mentors?> GetMentorWithMostStudentsAsync();
    Task<List<Mentors>> GetMentorsWithMultipleCoursesAsync();
}