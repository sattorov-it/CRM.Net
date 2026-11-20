namespace Application.DTOs;

public class GetStudentWithGroupDto
{
    public int StudentId { get; set; }
    public string FullName { get; set; } = null!;
    public string GroupName { get; set; } = null!;
}