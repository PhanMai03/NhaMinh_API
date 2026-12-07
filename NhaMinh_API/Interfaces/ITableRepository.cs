using NhaMinh.API.Entities;
namespace NhaMinh.API.Interfaces;
public interface ITableRepository
{
    Task<IEnumerable<DiningTable>> GetAllAsync(bool onlyActive, CancellationToken ct);
    Task<DiningTable?> GetByIdAsync(int id, CancellationToken ct);
    Task<int> CreateAsync(DiningTable entity, CancellationToken ct);
    Task<bool> UpdateAsync(DiningTable entity, CancellationToken ct);
    Task<bool> UpdateStatusAsync(int id, string status, CancellationToken ct);
    Task<bool> SoftDeleteAsync(int id, CancellationToken ct);
}
