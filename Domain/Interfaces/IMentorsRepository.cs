using Domain.Models;

namespace Domain.Interfaces;

public interface IMentorRepository
{
    Task<bool> AddMentorAsync(Mentors mentor);
    Task<bool> UpdateMentorAsync(Mentors mentor);
    Task<bool> DeleteMentorAsync(int mentorId);
    Task<Mentors?> GetMentorAsync(int mentorId);
    Task<List<Mentors>> GetMentorsAsync();

    Task<Mentors?> GetMentorWithMostStudentsAsync();
    Task<List<Mentors>> GetMentorsWithMultipleCoursesAsync();
}