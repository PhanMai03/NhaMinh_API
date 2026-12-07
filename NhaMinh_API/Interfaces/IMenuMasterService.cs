using NhaMinh.API.DTOs;
namespace NhaMinh.API.Interfaces;
public interface IMenuMasterService
{
    Task<IReadOnlyList<CategoryDto>> ListCategoriesAsync(bool onlyActive, CancellationToken ct);
    Task SaveCategoryAsync(int? id, UpsertCategoryDto request, CancellationToken ct);
    Task DeleteCategoryAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<ToppingDto>> ListToppingsAsync(bool onlyAvailable, CancellationToken ct);
    Task SaveToppingAsync(int? id, UpsertToppingDto request, CancellationToken ct);
    Task DeleteToppingAsync(int id, CancellationToken ct);
}
