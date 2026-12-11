using NhaMinh.API.DTOs;
namespace NhaMinh.API.Interfaces;
public interface IDrinkService
{
    Task<IReadOnlyList<DrinkDto>> ListAsync(int? categoryId, string? keyword, bool onlyAvailable, CancellationToken ct);
    Task<DrinkDto> GetAsync(int id, CancellationToken ct);
    Task SaveAsync(int? id, UpsertDrinkDto request, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
    Task UpdateAvailabilityAsync(int id, bool isAvailable, CancellationToken ct);
}
