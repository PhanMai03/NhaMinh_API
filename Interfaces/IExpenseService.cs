using NhaMinh.API.DTOs;

namespace NhaMinh.API.Interfaces;

public interface IExpenseService
{
    Task<IReadOnlyList<ExpenseDto>> GetAllAsync(int? month, int? year, string? category, CancellationToken ct);
    Task<ExpenseDto> GetByIdAsync(int id, CancellationToken ct);
    Task<ExpenseDto> CreateAsync(UpsertExpenseDto request, CancellationToken ct);
    Task<ExpenseDto> UpdateAsync(int id, UpsertExpenseDto request, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
}
