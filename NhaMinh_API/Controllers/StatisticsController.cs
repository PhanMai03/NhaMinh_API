using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NhaMinh.API.DTOs;
using NhaMinh.API.Interfaces;
using NhaMinh.API.Services;
namespace NhaMinh.API.Controllers;
[ApiController, Authorize(Roles = "Admin")]
[Route("api/statistics")]
[Route("api/admin/dashboard")]
public sealed class StatisticsController : ControllerBase
{
    private readonly IStatisticsService _service;
    public StatisticsController(IStatisticsService service) => _service = service;
    [HttpGet]
    public Task<DashboardStatisticsDto> Get(DateTime? fromDate, DateTime? toDate, string? range, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(range))
            return _service.GetAsync(fromDate, toDate, ct);

        var today = DateTime.Today;
        var normalizedRange = range.Trim().ToLowerInvariant();
        var start = normalizedRange switch
        {
            "today" => today,
            "week" or "7days" => today.AddDays(-6),
            "month" => new DateTime(today.Year, today.Month, 1),
            _ => throw new AppException("range phải là today, week, 7days hoặc month.")
        };

        return _service.GetAsync(start, today, ct);
    }
}
