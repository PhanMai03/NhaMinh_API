using NhaMinh.API.DTOs;
using NhaMinh.API.Entities;

namespace NhaMinh.API.Interfaces;

public interface ICartRepository
{
    Task<IReadOnlyList<CartItemDto>> GetByUserIdAsync(int userId, CancellationToken ct);
    Task<int> AddItemAsync(CartItem item, IReadOnlyList<int> toppingIds, CancellationToken ct);
    Task<bool> UpdateQuantityAsync(int id, int userId, int quantity, CancellationToken ct);
    Task<bool> SoftDeleteItemAsync(int id, int userId, CancellationToken ct);
    Task ClearByUserIdAsync(int userId, CancellationToken ct);
}
