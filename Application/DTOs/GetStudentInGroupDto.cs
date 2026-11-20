namespace Application.DTOs;

public class GetStudentInGroupDto
{
    public int StudentGroupId { get; set; }
    public int StudentId { get; set; }
    public string FullName { get; set; } = null!;
    public string Status { get; set; } = null!;
}