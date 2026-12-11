using NhaMinh.API.DTOs;
using NhaMinh.API.Entities;
namespace NhaMinh.API.Interfaces;
public interface IDrinkRepository
{
    Task<IReadOnlyList<DrinkDto>> GetAllAsync(int? categoryId, string? keyword, bool onlyAvailable, CancellationToken ct);
    Task<DrinkDto?> GetByIdAsync(int id, CancellationToken ct);
    Task<int> CreateWithSizesAsync(Drink entity, IReadOnlyList<DrinkSize> sizes, CancellationToken ct);
    Task<bool> UpdateWithSizesAsync(Drink entity, IReadOnlyList<DrinkSize> sizes, CancellationToken ct);
    Task<bool> SoftDeleteAsync(int id, CancellationToken ct);
    Task<bool> UpdateAvailabilityAsync(int id, bool isAvailable, CancellationToken ct);
}
