using Application.Interfaces;
using Application.Responses;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.V1;
[Authorize]
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class AnalyticsController(IAnalyticsService analyticsService) : ControllerBase
{
    private IAnalyticsService service = analyticsService;

    [HttpGet("completion-rate")]
    public async Task<ApiResponse<decimal>> GetCompletionRate()
    {
        return await service.GetCompletionRateAsync();
    }
}