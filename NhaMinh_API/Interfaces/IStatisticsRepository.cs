using NhaMinh.API.DTOs;

namespace NhaMinh.API.Interfaces;

public interface IStatisticsRepository
{
    Task<DashboardStatisticsDto> GetAsync(DateTime fromDate, DateTime toDateExclusive, CancellationToken ct);
}
