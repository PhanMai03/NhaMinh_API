using NhaMinh.API.Entities;

namespace NhaMinh.API.Interfaces;

public interface IExpenseRepository
{
    Task<IReadOnlyList<Expense>> GetAllAsync(int? month, int? year, string? category, CancellationToken ct);
    Task<Expense?> GetByIdAsync(int id, CancellationToken ct);
    Task<int> CreateAsync(Expense expense, CancellationToken ct);
    Task<bool> UpdateAsync(Expense expense, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);
}
