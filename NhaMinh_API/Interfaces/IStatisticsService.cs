using NhaMinh.API.DTOs;
namespace NhaMinh.API.Interfaces;
public interface IStatisticsService { Task<DashboardStatisticsDto> GetAsync(DateTime? fromDate, DateTime? toDate, CancellationToken ct); }
