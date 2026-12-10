using NhaMinh.API.Constants;
using NhaMinh.API.DTOs;
using NhaMinh.API.Entities;
using NhaMinh.API.Interfaces;

namespace NhaMinh.API.Services;

public class OrderService : IOrderService
{
    private static readonly HashSet<string> ValidOrderTypes = new(StringComparer.OrdinalIgnoreCase) { "DineIn", "TakeAway", "Delivery" };
    private static readonly HashSet<string> ValidOrderStatuses = new(StringComparer.OrdinalIgnoreCase) { "Pending", "Preparing", "Ready", "Completed", "Cancelled" };
    private static readonly HashSet<string> ValidPaymentMethods = new(StringComparer.OrdinalIgnoreCase) { "Cash", "Transfer" };
    private static readonly HashSet<string> ValidPaymentStatuses = new(StringComparer.OrdinalIgnoreCase) { "Unpaid", "Paid" };

    private readonly IOrderRepository _orders;
    private readonly ICartRepository _cart;
    private readonly IDrinkRepository _drinks;
    private readonly IToppingRepository _toppings;
    private readonly ITableRepository _tables;

    public OrderService(IOrderRepository orders, ICartRepository cart, IDrinkRepository drinks, IToppingRepository toppings, ITableRepository tables)
    {
        _orders = orders;
        _cart = cart;
        _drinks = drinks;
        _toppings = toppings;
        _tables = tables;
    }

    public async Task<OrderDto> CreateOrderAsync(int userId, CreateOrderDto request, CancellationToken ct)
    {
        if (!ValidOrderTypes.Contains(request.OrderType))
            throw new AppException("Loại đơn hàng không hợp lệ (DineIn, TakeAway, Delivery).");

        if (!ValidPaymentMethods.Contains(request.PaymentMethod))
            throw new AppException("Phương thức thanh toán không hợp lệ (Cash, Transfer).");

        if (request.OrderType.Equals("DineIn", StringComparison.OrdinalIgnoreCase))
        {
            if (!request.TableId.HasValue)
                throw new AppException("Vui lòng chọn bàn cho đơn dùng tại quán.");
            var table = await _tables.GetByIdAsync(request.TableId.Value, ct) ?? throw new AppException("Không tìm thấy bàn.", 404);
            if (!table.IsActive)
                throw new AppException("Bàn này hiện không hoạt động.");
        }

        if (request.OrderType.Equals("Delivery", StringComparison.OrdinalIgnoreCase))
        {
            if (string.IsNullOrWhiteSpace(request.ReceiverName) || string.IsNullOrWhiteSpace(request.ReceiverPhone) || string.IsNullOrWhiteSpace(request.ShippingAddress))
                throw new AppException("Vui lòng nhập đầy đủ tên người nhận, số điện thoại và địa chỉ giao hàng.");
        }

        List<CreateOrderItemDto> sourceItems;
        if (request.FromCart)
        {
            var cartItems = await _cart.GetByUserIdAsync(userId, ct);
            if (cartItems.Count == 0)
                throw new AppException("Giỏ hàng đang trống.");
            sourceItems = cartItems.Select(ci => new CreateOrderItemDto
            {
                DrinkId = ci.DrinkId,
                SizeName = ci.SizeName,
                IceLevel = ci.IceLevel,
                SugarLevel = ci.SugarLevel,
                Quantity = ci.Quantity,
                ToppingIds = ci.Toppings.Select(t => t.ToppingId).ToList()
            }).ToList();
        }
        else
        {
            if (request.Items is null || request.Items.Count == 0)
                throw new AppException("Đơn hàng phải có ít nhất 1 món.");
            sourceItems = request.Items;
        }

        var availableToppings = (await _toppings.GetAllAsync(false, ct)).ToDictionary(t => t.Id);
        var builtItems = new List<(OrderItem Item, IReadOnlyList<OrderItemTopping> Toppings)>();
        decimal totalAmount = 0;

        foreach (var reqItem in sourceItems)
        {
            var drink = await _drinks.GetByIdAsync(reqItem.DrinkId, ct) ?? throw new AppException($"Không tìm thấy món #{reqItem.DrinkId}.", 404);
            if (!drink.IsAvailable)
                throw new AppException($"Món '{drink.Name}' hiện tạm ngưng phục vụ.");

            var sizeName = string.IsNullOrWhiteSpace(reqItem.SizeName) ? "M" : reqItem.SizeName.Trim().ToUpperInvariant();
            var matchedSize = drink.Sizes.FirstOrDefault(s => s.SizeName.Equals(sizeName, StringComparison.OrdinalIgnoreCase));
            if (drink.Sizes.Count > 0 && matchedSize is null)
                throw new AppException($"Kích cỡ '{sizeName}' không hợp lệ cho món '{drink.Name}'.");

            var orderToppings = new List<OrderItemTopping>();
            foreach (var toppingId in reqItem.ToppingIds.Distinct())
            {
                if (!availableToppings.TryGetValue(toppingId, out var topping) || !topping.IsAvailable)
                    throw new AppException($"Topping #{toppingId} không khả dụng.");
                orderToppings.Add(new OrderItemTopping
                {
                    ToppingId = topping.Id,
                    ToppingNameSnapshot = topping.Name,
                    Price = topping.Price
                });
            }

            var unitPrice = drink.BasePrice + (matchedSize?.ExtraPrice ?? 0) + orderToppings.Sum(t => t.Price);
            totalAmount += unitPrice * reqItem.Quantity;

            var orderItem = new OrderItem
            {
                DrinkId = drink.Id,
                DrinkNameSnapshot = drink.Name,
                SizeName = sizeName,
                IceLevel = string.IsNullOrWhiteSpace(reqItem.IceLevel) ? "100%" : reqItem.IceLevel.Trim(),
                SugarLevel = string.IsNullOrWhiteSpace(reqItem.SugarLevel) ? "100%" : reqItem.SugarLevel.Trim(),
                Quantity = reqItem.Quantity,
                UnitPrice = unitPrice
            };

            builtItems.Add((orderItem, orderToppings));
        }

        var order = new Order
        {
            UserId = userId,
            TableId = request.OrderType.Equals("DineIn", StringComparison.OrdinalIgnoreCase) ? request.TableId : null,
            OrderCode = $"NM-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(1000, 9999)}",
            OrderType = ValidOrderTypes.First(x => x.Equals(request.OrderType, StringComparison.OrdinalIgnoreCase)),
            OrderDate = DateTime.UtcNow,
            TotalAmount = totalAmount,
            Status = "Pending",
            PaymentMethod = ValidPaymentMethods.First(x => x.Equals(request.PaymentMethod, StringComparison.OrdinalIgnoreCase)),
            PaymentStatus = "Unpaid",
            ReceiverName = request.ReceiverName?.Trim(),
            ReceiverPhone = request.ReceiverPhone?.Trim(),
            ShippingAddress = request.ShippingAddress?.Trim(),
            Note = request.Note?.Trim()
        };

        var created = await _orders.CreateAsync(order, builtItems, ct);

        if (order.TableId.HasValue)
            await _tables.UpdateStatusAsync(order.TableId.Value, "Occupied", ct);

        if (request.FromCart)
            await _cart.ClearByUserIdAsync(userId, ct);

        return created;
    }

    public Task<IReadOnlyList<OrderDto>> GetMyOrdersAsync(int userId, CancellationToken ct)
    {
        return _orders.GetByUserIdAsync(userId, ct);
    }

    public Task<IReadOnlyList<OrderDto>> GetAllOrdersAsync(string? status, CancellationToken ct)
    {
        return _orders.GetAllAsync(status, ct);
    }

    public async Task<OrderDto> GetByIdAsync(int id, int requesterUserId, string requesterRole, CancellationToken ct)
    {
        var order = await _orders.GetByIdAsync(id, ct) ?? throw new AppException("Không tìm thấy đơn hàng.", 404);
        var isPrivileged = requesterRole == RoleCodes.Admin || requesterRole == RoleCodes.Staff;
        if (!isPrivileged && order.UserId != requesterUserId)
            throw new AppException("Bạn không có quyền xem đơn hàng này.", 403);
        return order;
    }

    public async Task UpdateStatusAsync(int id, UpdateOrderStatusDto request, CancellationToken ct)
    {
        if (!ValidOrderStatuses.Contains(request.Status))
            throw new AppException("Trạng thái đơn hàng không hợp lệ.");

        string? normalizedPayment = null;
        if (!string.IsNullOrWhiteSpace(request.PaymentStatus))
        {
            if (!ValidPaymentStatuses.Contains(request.PaymentStatus))
                throw new AppException("Trạng thái thanh toán không hợp lệ (Unpaid, Paid).");
            normalizedPayment = ValidPaymentStatuses.First(x => x.Equals(request.PaymentStatus, StringComparison.OrdinalIgnoreCase));
        }

        var normalizedStatus = ValidOrderStatuses.First(x => x.Equals(request.Status, StringComparison.OrdinalIgnoreCase));
        var existing = await _orders.GetByIdAsync(id, ct) ?? throw new AppException("Không tìm thấy đơn hàng.", 404);

        if (!await _orders.UpdateStatusAsync(id, normalizedStatus, normalizedPayment, ct))
            throw new AppException("Không tìm thấy đơn hàng.", 404);

        if (existing.TableId.HasValue && (normalizedStatus == "Completed" || normalizedStatus == "Cancelled"))
            await _tables.UpdateStatusAsync(existing.TableId.Value, "Available", ct);
    }
}
