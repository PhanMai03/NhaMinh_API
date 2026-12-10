using NhaMinh.API.DTOs;

namespace NhaMinh.API.Interfaces;

public interface ICartService
{
    Task<CartSummaryDto> GetCartAsync(int userId, CancellationToken ct);
    Task<CartSummaryDto> AddItemAsync(int userId, AddCartItemDto request, CancellationToken ct);
    Task UpdateQuantityAsync(int userId, int itemId, int quantity, CancellationToken ct);
    Task RemoveItemAsync(int userId, int itemId, CancellationToken ct);
    Task ClearCartAsync(int userId, CancellationToken ct);
}
