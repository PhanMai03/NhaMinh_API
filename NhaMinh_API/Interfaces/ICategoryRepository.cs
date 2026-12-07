using NhaMinh.API.Entities;
namespace NhaMinh.API.Interfaces;
public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetAllAsync(bool onlyActive, CancellationToken ct);
    Task<Category?> GetByIdAsync(int id, CancellationToken ct);
    Task<int> CreateAsync(Category entity, CancellationToken ct);
    Task<bool> UpdateAsync(Category entity, CancellationToken ct);
    Task<bool> SoftDeleteAsync(int id, CancellationToken ct);
}
