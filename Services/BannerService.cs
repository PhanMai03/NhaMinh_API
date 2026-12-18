using Microsoft.EntityFrameworkCore;
using NhaMinh.API.Data;
using NhaMinh.API.DTOs;
using NhaMinh.API.Entities;
using NhaMinh.API.Interfaces;

namespace NhaMinh.API.Services;

public sealed class BannerService(AppDbContext db) : IBannerService
{
    public async Task<IReadOnlyList<BannerDto>> ListAsync(bool publicOnly, CancellationToken ct)
    {
        var now = DateTimeOffset.UtcNow;
        var query = db.Banners.AsNoTracking().Where(x => !x.IsDeleted);
        if (publicOnly)
            query = query.Where(x => x.IsActive && (!x.StartDate.HasValue || x.StartDate <= now) && (!x.EndDate.HasValue || x.EndDate >= now));
        return await query.OrderBy(x => x.DisplayOrder).ThenByDescending(x => x.Id).Select(MapExpression).ToListAsync(ct);
    }

    public async Task<BannerDto> SaveAsync(int? id, UpsertBannerDto request, CancellationToken ct)
    {
        if (request.StartDate.HasValue && request.EndDate.HasValue && request.EndDate < request.StartDate)
            throw new AppException("Thời gian kết thúc banner phải sau thời gian bắt đầu.");
        var banner = id.HasValue ? await db.Banners.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct) : null;
        if (id.HasValue && banner is null) throw new AppException("Không tìm thấy banner.", 404);
        banner ??= new Banner { CreatedDate = DateTime.UtcNow };
        banner.Title = request.Title.Trim(); banner.ImageUrl = request.ImageUrl.Trim(); banner.LinkUrl = request.LinkUrl?.Trim();
        banner.DisplayOrder = request.DisplayOrder; banner.IsActive = request.IsActive; banner.StartDate = request.StartDate; banner.EndDate = request.EndDate;
        banner.UpdatedDate = DateTime.UtcNow;
        if (!id.HasValue) db.Banners.Add(banner);
        await db.SaveChangesAsync(ct);
        return Map(banner);
    }

    public async Task DeleteAsync(int id, CancellationToken ct) { var x = await Find(id, ct); x.IsDeleted = true; x.UpdatedDate = DateTime.UtcNow; await db.SaveChangesAsync(ct); }
    public async Task SetActiveAsync(int id, bool isActive, CancellationToken ct) { var x = await Find(id, ct); x.IsActive = isActive; x.UpdatedDate = DateTime.UtcNow; await db.SaveChangesAsync(ct); }
    private async Task<Banner> Find(int id, CancellationToken ct) => await db.Banners.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct) ?? throw new AppException("Không tìm thấy banner.", 404);
    private static BannerDto Map(Banner x) => new() { Id = x.Id, Title = x.Title, ImageUrl = x.ImageUrl, LinkUrl = x.LinkUrl, DisplayOrder = x.DisplayOrder, IsActive = x.IsActive, StartDate = x.StartDate, EndDate = x.EndDate };
    private static readonly System.Linq.Expressions.Expression<Func<Banner, BannerDto>> MapExpression = x => new BannerDto { Id = x.Id, Title = x.Title, ImageUrl = x.ImageUrl, LinkUrl = x.LinkUrl, DisplayOrder = x.DisplayOrder, IsActive = x.IsActive, StartDate = x.StartDate, EndDate = x.EndDate };
}
