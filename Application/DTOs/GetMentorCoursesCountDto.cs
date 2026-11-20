namespace Application.DTOs;

public class GetMentorCoursesCountDto
{
    public string FullName { get; set; } = null!;
    public int CoursesCount { get; set; }
}