using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public class Mentors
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

    [Required]
    [MaxLength(100)]
    public string Specialization { get; set; } = null!;

    public List<Groups> Groups { get; set; } = new();
}