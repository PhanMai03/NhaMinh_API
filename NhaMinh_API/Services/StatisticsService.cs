using NhaMinh.API.DTOs;
using NhaMinh.API.Interfaces;
namespace NhaMinh.API.Services;
public sealed class StatisticsService : IStatisticsService
{
    private readonly IStatisticsRepository _repository;
    public StatisticsService(IStatisticsRepository repository) => _repository = repository;
    public Task<DashboardStatisticsDto> GetAsync(DateTime? fromDate, DateTime? toDate, CancellationToken ct)
    { var from = (fromDate ?? DateTime.Today).Date; var to = (toDate ?? from).Date; if (to < from) throw new AppException("toDate phải lớn hơn hoặc bằng fromDate."); return _repository.GetAsync(from, to.AddDays(1), ct); }
}
