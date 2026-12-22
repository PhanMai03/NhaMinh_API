using NhaMinh.API.DTOs;

namespace NhaMinh.API.Interfaces;

public interface IOrderService
{
    Task<OrderDto> CreateOrderAsync(int userId, CreateOrderDto request, CancellationToken ct);
    Task<IReadOnlyList<OrderDto>> GetMyOrdersAsync(int userId, CancellationToken ct);
    Task<IReadOnlyList<OrderDto>> GetAllOrdersAsync(string? status, CancellationToken ct);
    Task<OrderDto> GetByIdAsync(int id, int requesterUserId, string requesterRole, CancellationToken ct);
    Task<OrderDto> UpdateStatusAsync(int id, UpdateOrderStatusDto request, string requesterRole, CancellationToken ct);
    Task<OrderDto> MoveToTableAsync(int orderId, int tableId, CancellationToken ct);
    Task<OrderDto> UpdateItemAsync(int orderId, int itemId, UpdateOrderItemDto request, CancellationToken ct);
    Task<OrderDto> MergeAsync(int sourceOrderId, int targetOrderId, CancellationToken ct);
    Task<OrderDto> SplitItemAsync(int orderId, int itemId, SplitOrderItemDto request, CancellationToken ct);
    Task<OrderDto> CancelItemQuantityAsync(int orderId, int itemId, CancelOrderItemQuantityDto request, CancellationToken ct);
    Task<OrderBillPrintDto> GetBillPrintAsync(int orderId, CancellationToken ct);
    Task<IReadOnlyList<CupLabelPrintDto>> GetCupLabelsPrintAsync(int orderId, CancellationToken ct);
}
