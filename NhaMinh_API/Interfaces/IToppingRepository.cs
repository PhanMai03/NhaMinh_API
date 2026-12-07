using NhaMinh.API.Entities;
namespace NhaMinh.API.Interfaces;
public interface IToppingRepository
{
    Task<IEnumerable<Topping>> GetAllAsync(bool onlyAvailable, CancellationToken ct);
    Task<Topping?> GetByIdAsync(int id, CancellationToken ct);
    Task<int> CreateAsync(Topping entity, CancellationToken ct);
    Task<bool> UpdateAsync(Topping entity, CancellationToken ct);
    Task<bool> SoftDeleteAsync(int id, CancellationToken ct);
}
