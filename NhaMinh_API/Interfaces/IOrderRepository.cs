using NhaMinh.API.DTOs;
using NhaMinh.API.Entities;

namespace NhaMinh.API.Interfaces;

public interface IOrderRepository
{
    Task<OrderDto> CreateAsync(Order order, IReadOnlyList<(OrderItem Item, IReadOnlyList<OrderItemTopping> Toppings)> items, CancellationToken ct);
    Task<IReadOnlyList<OrderDto>> GetByUserIdAsync(int userId, CancellationToken ct);
    Task<IReadOnlyList<OrderDto>> GetAllAsync(string? status, CancellationToken ct);
    Task<OrderDto?> GetByIdAsync(int id, CancellationToken ct);
    Task<bool> UpdateStatusAsync(int id, string status, string? paymentStatus, CancellationToken ct);
}
