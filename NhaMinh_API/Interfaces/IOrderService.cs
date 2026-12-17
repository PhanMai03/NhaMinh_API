using NhaMinh.API.DTOs;

namespace NhaMinh.API.Interfaces;

public interface IOrderService
{
    Task<OrderDto> CreateOrderAsync(int userId, CreateOrderDto request, CancellationToken ct);
    Task<IReadOnlyList<OrderDto>> GetMyOrdersAsync(int userId, CancellationToken ct);
    Task<IReadOnlyList<OrderDto>> GetAllOrdersAsync(string? status, CancellationToken ct);
    Task<OrderDto> GetByIdAsync(int id, int requesterUserId, string requesterRole, CancellationToken ct);
    Task UpdateStatusAsync(int id, UpdateOrderStatusDto request, string requesterRole, CancellationToken ct);
}
