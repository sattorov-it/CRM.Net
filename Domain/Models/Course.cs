using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public class Course
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = null!;

    [Required]
    [MaxLength(500)]
    public string Description { get; set; } = null!;

    public int DurationWeeks { get; set; }

    public List<Groups> Groups { get; set; } = new();
}