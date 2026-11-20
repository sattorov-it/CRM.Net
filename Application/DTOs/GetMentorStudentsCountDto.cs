namespace Application.DTOs;

public class GetMentorStudentsCountDto
{
    public string FullName { get; set; } = null!;
    public int StudentsCount { get; set; }
}