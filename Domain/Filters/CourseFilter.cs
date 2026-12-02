namespace Domain.Filters;

public class CourseFilter
{
    public string? Title { get; set; }

    public int? MinDurationWeeks { get; set; }

    public int? MaxDurationWeeks { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}