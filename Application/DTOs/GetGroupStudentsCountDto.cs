namespace Application.DTOs;

public class GetGroupStudentsCountDto
{
    public string GroupName { get; set; } = null!;
    public int StudentsCount { get; set; }
}