using NhaMinh.API.DTOs;

namespace NhaMinh.API.Interfaces;

public interface IBannerService
{
    Task<IReadOnlyList<BannerDto>> ListAsync(bool publicOnly, CancellationToken ct);
    Task<BannerDto> SaveAsync(int? id, UpsertBannerDto request, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
    Task SetActiveAsync(int id, bool isActive, CancellationToken ct);
}
