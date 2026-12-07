using NhaMinh.API.DTOs;
using NhaMinh.API.Entities;
using NhaMinh.API.Interfaces;
namespace NhaMinh.API.Services;
public class MenuMasterService : IMenuMasterService
{
    private readonly ICategoryRepository _categories; private readonly IToppingRepository _toppings;
    public MenuMasterService(ICategoryRepository categories, IToppingRepository toppings) { _categories = categories; _toppings = toppings; }
    public async Task<IReadOnlyList<CategoryDto>> ListCategoriesAsync(bool onlyActive, CancellationToken ct) { return (await _categories.GetAllAsync(onlyActive, ct)).Select(Map).ToList(); }
    public async Task SaveCategoryAsync(int? id, UpsertCategoryDto request, CancellationToken ct)
    { var x = id.HasValue ? await _categories.GetByIdAsync(id.Value, ct) ?? throw new AppException("Không tìm thấy danh mục.", 404) : new Category(); x.Name = request.Name.Trim(); x.Description = request.Description?.Trim(); x.IsActive = request.IsActive; if (id.HasValue) { if (!await _categories.UpdateAsync(x, ct)) throw new AppException("Không tìm thấy danh mục.", 404); } else { await _categories.CreateAsync(x, ct); } }
    public async Task DeleteCategoryAsync(int id, CancellationToken ct) { if (!await _categories.SoftDeleteAsync(id, ct)) throw new AppException("Không tìm thấy danh mục để xóa.", 404); }
    public async Task<IReadOnlyList<ToppingDto>> ListToppingsAsync(bool onlyAvailable, CancellationToken ct) { return (await _toppings.GetAllAsync(onlyAvailable, ct)).Select(Map).ToList(); }
    public async Task SaveToppingAsync(int? id, UpsertToppingDto request, CancellationToken ct)
    { var x = id.HasValue ? await _toppings.GetByIdAsync(id.Value, ct) ?? throw new AppException("Không tìm thấy topping.", 404) : new Topping(); x.Name = request.Name.Trim(); x.Price = request.Price; x.IsAvailable = request.IsAvailable; if (id.HasValue) { if (!await _toppings.UpdateAsync(x, ct)) throw new AppException("Không tìm thấy topping.", 404); } else { await _toppings.CreateAsync(x, ct); } }
    public async Task DeleteToppingAsync(int id, CancellationToken ct) { if (!await _toppings.SoftDeleteAsync(id, ct)) throw new AppException("Không tìm thấy topping để xóa.", 404); }
    private static CategoryDto Map(Category x) { return new CategoryDto { Id = x.Id, Name = x.Name, Description = x.Description, IsActive = x.IsActive }; }
    private static ToppingDto Map(Topping x) { return new ToppingDto { Id = x.Id, Name = x.Name, Price = x.Price, IsAvailable = x.IsAvailable }; }
}
