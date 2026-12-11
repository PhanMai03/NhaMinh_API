using NhaMinh.API.DTOs;
using NhaMinh.API.Entities;
using NhaMinh.API.Interfaces;

namespace NhaMinh.API.Services;

public sealed class ExpenseService : IExpenseService
{
    private static readonly HashSet<string> Categories = new(StringComparer.OrdinalIgnoreCase) { "Ingredient", "Packaging", "Utility", "Salary", "Other" };
    private readonly IExpenseRepository _repository;
    public ExpenseService(IExpenseRepository repository) => _repository = repository;
    public async Task<IReadOnlyList<ExpenseDto>> GetAllAsync(int? month, int? year, string? category, CancellationToken ct)
    {
        if (month is < 1 or > 12 || year is < 2000 or > 9999) throw new AppException("Bộ lọc tháng/năm không hợp lệ.");
        if (!string.IsNullOrWhiteSpace(category) && !Categories.Contains(category)) throw new AppException("Category không hợp lệ.");
        return (await _repository.GetAllAsync(month, year, category, ct)).Select(Map).ToList();
    }
    public async Task<ExpenseDto> GetByIdAsync(int id, CancellationToken ct) => Map(await _repository.GetByIdAsync(id, ct) ?? throw new AppException("Không tìm thấy khoản chi.", 404));
    public async Task<ExpenseDto> CreateAsync(UpsertExpenseDto request, CancellationToken ct) { var e = Validate(request); e.Id = await _repository.CreateAsync(e, ct); return Map(e); }
    public async Task<ExpenseDto> UpdateAsync(int id, UpsertExpenseDto request, CancellationToken ct) { var e = Validate(request); e.Id = id; if (!await _repository.UpdateAsync(e, ct)) throw new AppException("Không tìm thấy khoản chi.", 404); return Map(e); }
    public async Task DeleteAsync(int id, CancellationToken ct) { if (!await _repository.DeleteAsync(id, ct)) throw new AppException("Không tìm thấy khoản chi.", 404); }
    private static Expense Validate(UpsertExpenseDto r) { if (string.IsNullOrWhiteSpace(r.Title) || !Categories.Contains(r.Category)) throw new AppException("Title và Category là bắt buộc; Category phải là Ingredient, Packaging, Utility, Salary hoặc Other."); return new Expense { Title = r.Title.Trim(), Category = Categories.First(x => x.Equals(r.Category, StringComparison.OrdinalIgnoreCase)), Quantity = r.Quantity.Trim(), Amount = r.Amount, ExpenseDate = r.ExpenseDate, Note = r.Note?.Trim() }; }
    private static ExpenseDto Map(Expense e) => new() { Id=e.Id, Title=e.Title, Category=e.Category, Quantity=e.Quantity, Amount=e.Amount, ExpenseDate=e.ExpenseDate, Note=e.Note };
}
