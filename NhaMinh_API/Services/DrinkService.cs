using NhaMinh.API.DTOs;
using NhaMinh.API.Entities;
using NhaMinh.API.Interfaces;
namespace NhaMinh.API.Services;
public class DrinkService : IDrinkService
{
    private readonly IDrinkRepository _drinks; 
    private readonly ICategoryRepository _categories;
    public DrinkService(IDrinkRepository drinks, ICategoryRepository categories) { _drinks = drinks; _categories = categories; }
    public Task<IReadOnlyList<DrinkDto>> ListAsync(int? categoryId, string? keyword, bool onlyAvailable, CancellationToken ct) { return _drinks.GetAllAsync(categoryId, keyword, onlyAvailable, ct); }
    public async Task<DrinkDto> GetAsync(int id, CancellationToken ct) { return await _drinks.GetByIdAsync(id, ct) ?? throw new AppException("Không tìm thấy món nước.", 404); }
    public async Task SaveAsync(int? id, UpsertDrinkDto request, CancellationToken ct)
    {
        if (await _categories.GetByIdAsync(request.CategoryId, ct) is null) throw new AppException("Danh mục không tồn tại.");
        var entity = new Drink { Id = id ?? 0, CategoryId = request.CategoryId, Name = request.Name.Trim(), Description = request.Description?.Trim(), BasePrice = request.BasePrice, ImageUrl = request.ImageUrl?.Trim(), IsAvailable = request.IsAvailable };
        var sizes = request.Sizes.Count > 0 ? request.Sizes.Select(s => new DrinkSize { SizeName = s.SizeName.Trim().ToUpperInvariant(), ExtraPrice = s.ExtraPrice }).ToList() : new List<DrinkSize> { new DrinkSize { SizeName = "M" } };
        if (id.HasValue) { if (!await _drinks.UpdateWithSizesAsync(entity, sizes, ct)) throw new AppException("Không tìm thấy món nước.", 404); } else { await _drinks.CreateWithSizesAsync(entity, sizes, ct); }
    }
    public async Task DeleteAsync(int id, CancellationToken ct) { if (!await _drinks.SoftDeleteAsync(id, ct)) throw new AppException("Không tìm thấy món nước để xóa.", 404); }
    public async Task UpdateAvailabilityAsync(int id, bool isAvailable, CancellationToken ct)
    {
        if (!await _drinks.UpdateAvailabilityAsync(id, isAvailable, ct))
            throw new AppException("Không tìm thấy món nước.", 404);
    }
}
