using NhaMinh.API.DTOs;

namespace NhaMinh.API.Interfaces;

public interface IReviewService
{
    Task<ReviewDto> CreateAsync(int userId, CreateReviewDto request, CancellationToken ct);
    Task<IReadOnlyList<ReviewDto>> ListByDrinkAsync(int drinkId, CancellationToken ct);
    Task<IReadOnlyList<ReviewDto>> ListByOrderAsync(int userId, int orderId, CancellationToken ct);
}
