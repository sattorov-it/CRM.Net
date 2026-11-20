using System.ComponentModel.DataAnnotations;
namespace Domain.Models;

public class Students
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string Email { get; set; } = null!;

    [Required]
    [MaxLength(20)]
    public string Phone { get; set; } = null!;

    public DateOnly EnrollmentDate { get; set; }

    public List<StudentGroups> StudentGroups { get; set; } = new();
}