namespace Application.DTOs;

public class CreateStudentGroupDto
{
    public int StudentId { get; set; }
    public int GroupId { get; set; }
    public string Status { get; set; } = null!;
}