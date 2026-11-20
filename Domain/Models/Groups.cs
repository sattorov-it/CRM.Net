using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models;

public class Groups
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string GroupName { get; set; } = null!;

    [ForeignKey("Course")]
    public int CourseId { get; set; }

    [ForeignKey("Mentor")]
    public int MentorId { get; set; }

    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public Course Course { get; set; } = null!;
    public Mentors Mentor { get; set; } = null!;
    public List<StudentGroups> StudentGroups { get; set; } = new();
}