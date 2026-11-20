using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models;

public class StudentGroups
{
    [Key]
    public int Id { get; set; }

    [ForeignKey("Student")]
    public int StudentId { get; set; }

    [ForeignKey("Group")]
    public int GroupId { get; set; }

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = null!;

    public Students Student { get; set; } = null!;
    public Groups Group { get; set; } = null!;
}