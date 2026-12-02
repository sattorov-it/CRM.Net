namespace Domain.Filters;

public class MentorFilter
{
    public string? Name { get; set; }

    public string? Specialization { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}