using Microsoft.EntityFrameworkCore;
using NhaMinh.API.Data;
using NhaMinh.API.DTOs;
using NhaMinh.API.Entities;
using NhaMinh.API.Interfaces;

namespace NhaMinh.API.Services;

public sealed class ReviewService(AppDbContext db) : IReviewService
{
    public async Task<ReviewDto> CreateAsync(int userId, CreateReviewDto request, CancellationToken ct)
    {
        if (request.Rating is < 1 or > 5) throw new AppException("Số sao phải từ 1 đến 5.");
        var order = await db.Orders.AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.OrderId && x.UserId == userId && !x.IsDeleted, ct)
            ?? throw new AppException("Không tìm thấy đơn hàng.", 404);
        if (!string.Equals(order.Status, "Completed", StringComparison.OrdinalIgnoreCase)) throw new AppException("Chỉ có thể đánh giá đơn đã hoàn thành.");
        var item = await db.OrderItems.AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.OrderItemId && x.OrderId == order.Id && !x.IsDeleted, ct)
            ?? throw new AppException("Món này không thuộc đơn hàng hoặc đã bị hủy.", 400);
        if (await db.Reviews.AnyAsync(x => x.OrderItemId == item.Id && x.UserId == userId, ct)) throw new AppException("Món này đã được đánh giá.", 409);
        var review = new Review { OrderId = order.Id, OrderItemId = item.Id, DrinkId = item.DrinkId, UserId = userId, Rating = request.Rating, Comment = request.Comment?.Trim(), CreatedDate = DateTime.UtcNow };
        db.Reviews.Add(review);
        await db.SaveChangesAsync(ct);
        return Map(review);
    }

    public async Task<IReadOnlyList<ReviewDto>> ListByDrinkAsync(int drinkId, CancellationToken ct)
        => await db.Reviews.AsNoTracking().Where(x => x.DrinkId == drinkId).OrderByDescending(x => x.CreatedDate).Select(x => new ReviewDto { Id = x.Id, OrderId = x.OrderId, OrderItemId = x.OrderItemId, DrinkId = x.DrinkId, Rating = x.Rating, Comment = x.Comment, CreatedDate = x.CreatedDate }).ToListAsync(ct);

    public async Task<IReadOnlyList<ReviewDto>> ListByOrderAsync(int userId, int orderId, CancellationToken ct)
    {
        if (!await db.Orders.AnyAsync(x => x.Id == orderId && x.UserId == userId && !x.IsDeleted, ct)) throw new AppException("Không tìm thấy đơn hàng.", 404);
        return await db.Reviews.AsNoTracking().Where(x => x.OrderId == orderId && x.UserId == userId).OrderBy(x => x.OrderItemId).Select(x => new ReviewDto { Id = x.Id, OrderId = x.OrderId, OrderItemId = x.OrderItemId, DrinkId = x.DrinkId, Rating = x.Rating, Comment = x.Comment, CreatedDate = x.CreatedDate }).ToListAsync(ct);
    }

    private static ReviewDto Map(Review x) => new() { Id = x.Id, OrderId = x.OrderId, OrderItemId = x.OrderItemId, DrinkId = x.DrinkId, Rating = x.Rating, Comment = x.Comment, CreatedDate = x.CreatedDate };
}
