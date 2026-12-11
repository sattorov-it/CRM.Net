using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Quartz;

namespace WebAPI.BackgroundTasks;

public class ReportGenerationJob(ApplicationDbContext appDbContext, IConfiguration config) : IJob
{
    private readonly ApplicationDbContext _context = appDbContext;
    private readonly IConfiguration _config = config;

    public async Task Execute(IJobExecutionContext context)
    {
        var students = await _context.Students.CountAsync();
        var groups = await _context.Groups.CountAsync();

        var report = new Report
        {
            GeneratedAt = DateTime.UtcNow,
            Summary = $"Amount of students: {students}, amount of groups: {groups}"
        };
        _context.Reports.Add(report);

        _context.Emails.Add(new EmailMessage
        {
            To = _config["Admin:Email"]!,
            Subject = "Daily report",
            Body = report.Summary
        });

        await _context.SaveChangesAsync();
    }
}