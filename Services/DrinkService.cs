using Microsoft.EntityFrameworkCore;
using NhaMinh.API.Data;
using NhaMinh.API.DTOs;
using NhaMinh.API.Entities;
using NhaMinh.API.Interfaces;

namespace NhaMinh.API.Services;

public sealed class DrinkService(AppDbContext db) : IDrinkService
{
    public async Task<IReadOnlyList<DrinkDto>> ListAsync(int? categoryId, string? keyword, bool onlyAvailable, CancellationToken ct)
    {
        var q = db.Drinks.AsNoTracking().Where(x => !x.IsDeleted && !(!db.Categories.Any(c => c.Id == x.CategoryId && !c.IsDeleted)) && (!categoryId.HasValue || x.CategoryId == categoryId) && (!onlyAvailable || x.IsAvailable));
        if (!string.IsNullOrWhiteSpace(keyword)) q = q.Where(x => x.Name.Contains(keyword.Trim()));
        return await Map(await q.OrderByDescending(x => x.Id).ToListAsync(ct), ct);
    }

    public async Task<DrinkDto> GetAsync(int id, CancellationToken ct)
    {
        var x = await db.Drinks.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct) ?? throw new AppException("Không tìm thấy món nước.", 404);
        return (await Map(new[] { x }, ct)).Single();
    }

    public async Task SaveAsync(int? id, UpsertDrinkDto r, CancellationToken ct)
    {
        if (!await db.Categories.AnyAsync(x => x.Id == r.CategoryId && !x.IsDeleted, ct)) throw new AppException("Danh mục không tồn tại.");
        var x = id.HasValue ? await db.Drinks.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct) ?? throw new AppException("Không tìm thấy món nước.", 404) : new Drink { CreatedDate = DateTime.UtcNow };
        x.CategoryId = r.CategoryId; x.Name = r.Name.Trim(); x.Description = r.Description?.Trim(); x.BasePrice = r.BasePrice; x.ImageUrl = r.ImageUrl?.Trim(); x.IsAvailable = r.IsAvailable;
        if (!id.HasValue) db.Drinks.Add(x);
        await db.SaveChangesAsync(ct);
        var old = await db.DrinkSizes.Where(s => s.DrinkId == x.Id && !s.IsDeleted).ToListAsync(ct); foreach (var s in old) s.IsDeleted = true;
        var sizes = r.Sizes.Count > 0 ? r.Sizes.Select(s => new DrinkSize { DrinkId = x.Id, SizeName = s.SizeName.Trim().ToUpperInvariant(), ExtraPrice = s.ExtraPrice }) : new[] { new DrinkSize { DrinkId = x.Id, SizeName = "M" } };
        db.DrinkSizes.AddRange(sizes); await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct) { var x = await db.Drinks.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct) ?? throw new AppException("Không tìm thấy món nước để xóa.", 404); x.IsDeleted = true; x.UpdatedDate = DateTime.UtcNow; await db.SaveChangesAsync(ct); }
    public async Task UpdateAvailabilityAsync(int id, bool available, CancellationToken ct) { var x = await db.Drinks.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct) ?? throw new AppException("Không tìm thấy món nước.", 404); x.IsAvailable = available; x.UpdatedDate = DateTime.UtcNow; await db.SaveChangesAsync(ct); }

    private async Task<List<DrinkDto>> Map(IEnumerable<Drink> drinks, CancellationToken ct)
    {
        var xs = drinks.ToList(); var ids = xs.Select(x => x.Id).ToList();
        var sizes = await db.DrinkSizes.AsNoTracking().Where(x => ids.Contains(x.DrinkId) && !x.IsDeleted).ToListAsync(ct);
        var cats = await db.Categories.AsNoTracking().Where(x => xs.Select(d => d.CategoryId).Contains(x.Id)).ToDictionaryAsync(x => x.Id, ct);
        var reviews = await db.Reviews.AsNoTracking().Where(x => ids.Contains(x.DrinkId)).ToListAsync(ct);
        return xs.Select(x => { var drinkReviews = reviews.Where(r => r.DrinkId == x.Id).ToList(); return new DrinkDto { Id = x.Id, CategoryId = x.CategoryId, CategoryName = cats.GetValueOrDefault(x.CategoryId)?.Name ?? string.Empty, Name = x.Name, Description = x.Description, BasePrice = x.BasePrice, ImageUrl = x.ImageUrl, IsAvailable = x.IsAvailable, AverageRating = drinkReviews.Count == 0 ? 0 : Math.Round((decimal)drinkReviews.Average(r => r.Rating), 1), ReviewCount = drinkReviews.Count, Sizes = sizes.Where(s => s.DrinkId == x.Id).Select(s => new DrinkSizeDto { Id = s.Id, SizeName = s.SizeName, ExtraPrice = s.ExtraPrice }).ToList() }; }).ToList();
    }
}
