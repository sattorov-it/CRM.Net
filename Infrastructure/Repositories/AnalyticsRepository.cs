using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AnalyticsRepository(ApplicationDbContext appDbContext) : IAnalyticsRepository
{
    private readonly ApplicationDbContext _context = appDbContext;

    public async Task<decimal> GetCompletionRateAsync()
    {
        var total = await _context.StudentGroups.CountAsync();
        if (total == 0)
        {
            return 0;
        }
        var finished = await _context.StudentGroups.CountAsync(x => x.Status == "Завершил");
        return Math.Round(100m * finished / total, 2);
    }
}