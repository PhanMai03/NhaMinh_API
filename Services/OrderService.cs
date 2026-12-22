using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;
using NhaMinh.API.Constants;
using NhaMinh.API.Data;
using NhaMinh.API.DTOs;
using NhaMinh.API.Entities;
using NhaMinh.API.Interfaces;
using NhaMinh.API.Hubs;

namespace NhaMinh.API.Services;

public sealed class OrderService(AppDbContext db, IVoucherService voucherService, IHubContext<RealtimeHub> hub) : IOrderService
{
    private static readonly HashSet<string> Types = new(StringComparer.OrdinalIgnoreCase) { "DineIn", "TakeAway", "Delivery" };
    private static readonly HashSet<string> Statuses = new(StringComparer.OrdinalIgnoreCase) { "Pending", "Preparing", "Ready", "Completed", "Cancelled" };
    private static readonly HashSet<string> Payments = new(StringComparer.OrdinalIgnoreCase) { "Cash", "Transfer" };

    public async Task<OrderDto> CreateOrderAsync(int uid, CreateOrderDto r, CancellationToken ct)
    {
        if (!Types.Contains(r.OrderType) || !Payments.Contains(r.PaymentMethod)) throw new AppException("Thông tin đơn hàng không hợp lệ.");
        if (r.OrderType.Equals("DineIn", StringComparison.OrdinalIgnoreCase) && (!r.TableId.HasValue || !await db.Tables.AnyAsync(x => x.Id == r.TableId && !x.IsDeleted && x.IsActive, ct))) throw new AppException("Vui lòng chọn bàn hợp lệ.");
        if (r.OrderType.Equals("Delivery", StringComparison.OrdinalIgnoreCase) && (string.IsNullOrWhiteSpace(r.ReceiverName) || string.IsNullOrWhiteSpace(r.ReceiverPhone) || string.IsNullOrWhiteSpace(r.ShippingAddress))) throw new AppException("Vui lòng nhập đủ thông tin giao hàng.");
        var source = r.FromCart ? await CartItems(uid, ct) : r.Items;
        if (source.Count == 0) throw new AppException("Đơn hàng phải có ít nhất 1 món.");
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var order = new Order { UserId = uid, TableId = r.OrderType.Equals("DineIn", StringComparison.OrdinalIgnoreCase) ? r.TableId : null, OrderCode = $"NM-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(1000, 9999)}", OrderType = Types.First(x => x.Equals(r.OrderType, StringComparison.OrdinalIgnoreCase)), OrderDate = DateTime.UtcNow, Status = "Pending", PaymentMethod = Payments.First(x => x.Equals(r.PaymentMethod, StringComparison.OrdinalIgnoreCase)), PaymentStatus = "Unpaid", ReceiverName = r.ReceiverName?.Trim(), ReceiverPhone = r.ReceiverPhone?.Trim(), ShippingAddress = r.ShippingAddress?.Trim(), Note = r.Note?.Trim(), CreatedDate = DateTime.UtcNow };
        db.Orders.Add(order); await db.SaveChangesAsync(ct);
        foreach (var i in source)
        {
            var d = await db.Drinks.FirstOrDefaultAsync(x => x.Id == i.DrinkId && !x.IsDeleted, ct) ?? throw new AppException($"Không tìm thấy món #{i.DrinkId}.", 404);
            if (!d.IsAvailable) throw new AppException($"Món '{d.Name}' hiện tạm ngưng phục vụ.");
            var sn = string.IsNullOrWhiteSpace(i.SizeName) ? "M" : i.SizeName.Trim().ToUpperInvariant();
            var sz = await db.DrinkSizes.FirstOrDefaultAsync(x => x.DrinkId == d.Id && !x.IsDeleted && x.SizeName == sn, ct);
            var tops = await db.Toppings.Where(x => i.ToppingIds.Contains(x.Id) && !x.IsDeleted && x.IsAvailable).ToListAsync(ct);
            if (tops.Count != i.ToppingIds.Distinct().Count()) throw new AppException("Topping không khả dụng.");
            var unit = d.BasePrice + (sz?.ExtraPrice ?? 0) + tops.Sum(x => x.Price); order.TotalAmount += unit * i.Quantity;
            var oi = new OrderItem { OrderId = order.Id, DrinkId = d.Id, DrinkNameSnapshot = d.Name, SizeName = sn, IceLevel = i.IceLevel, SugarLevel = i.SugarLevel, Note = i.Note?.Trim(), Quantity = i.Quantity, UnitPrice = unit, CreatedDate = DateTime.UtcNow };
            db.OrderItems.Add(oi); await db.SaveChangesAsync(ct);
            db.OrderItemToppings.AddRange(tops.Select(t => new OrderItemTopping { OrderItemId = oi.Id, ToppingId = t.Id, ToppingNameSnapshot = t.Name, Price = t.Price, CreatedDate = DateTime.UtcNow }));
        }
        if (!string.IsNullOrWhiteSpace(r.VoucherCode)) { var v = await voucherService.ReserveAsync(r.VoucherCode, order.TotalAmount, ct); order.VoucherId = v.Id; order.VoucherCodeSnapshot = v.Code; order.DiscountAmount = v.Discount; order.TotalAmount -= v.Discount; }
        if (order.TableId.HasValue) { var table = await db.Tables.FindAsync(new object[] { order.TableId.Value }, ct); if (table is not null) table.Status = "Occupied"; }
        await db.SaveChangesAsync(ct);
        if (r.FromCart) { var cart = await db.CartItems.Where(x => x.UserId == uid && !x.IsDeleted).ToListAsync(ct); foreach (var x in cart) x.IsDeleted = true; await db.SaveChangesAsync(ct); }
        await transaction.CommitAsync(ct);
        var created = await GetByIdAsync(order.Id, uid, "Admin", ct);
        await hub.Clients.Group("employees").SendAsync("OrderCreated", created, ct);
        if (created.UserId is int customerId)
            await hub.Clients.Group(RealtimeHub.UserGroup(customerId)).SendAsync("OrderUpdated", created, ct);
        return created;
    }

    public Task<IReadOnlyList<OrderDto>> GetMyOrdersAsync(int uid, CancellationToken ct) => List(null, uid, false, ct);
    public Task<IReadOnlyList<OrderDto>> GetAllOrdersAsync(string? status, CancellationToken ct) => List(status, null, true, ct);

    public async Task<OrderDto> GetByIdAsync(int id, int uid, string role, CancellationToken ct)
    { var o = await db.Orders.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct) ?? throw new AppException("Không tìm thấy đơn hàng.", 404); if (!RoleCodes.IsEmployee(role) && o.UserId != uid) throw new AppException("Bạn không có quyền xem đơn hàng này.", 403); return await Map(o, ct); }

    public async Task<OrderDto> UpdateStatusAsync(int id, UpdateOrderStatusDto r, string requesterRole, CancellationToken ct)
    {
        if (!Statuses.Contains(r.Status)) throw new AppException("Trạng thái đơn hàng không hợp lệ.");
        var o = await db.Orders.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct) ?? throw new AppException("Không tìm thấy đơn hàng.", 404);
        if (o.Status.Equals("Completed", StringComparison.OrdinalIgnoreCase) && !string.Equals(requesterRole, RoleCodes.Admin, StringComparison.OrdinalIgnoreCase)) throw new AppException("Chỉ Admin mới có quyền sửa hoặc hủy đơn đã hoàn tất.", 403);
        o.Status = Statuses.First(x => x.Equals(r.Status, StringComparison.OrdinalIgnoreCase)); if (!string.IsNullOrWhiteSpace(r.PaymentStatus)) o.PaymentStatus = r.PaymentStatus;
        if (o.TableId.HasValue && (o.Status == "Completed" || o.Status == "Cancelled")) { var t = await db.Tables.FindAsync(new object[] { o.TableId.Value }, ct); if (t is not null) t.Status = "Available"; }
        await db.SaveChangesAsync(ct);
        var updated = await GetByIdAsync(id, o.UserId ?? 0, requesterRole, ct);
        await hub.Clients.Group("employees").SendAsync("OrderStatusChanged", updated, ct);
        if (o.UserId is int customerId)
            await hub.Clients.Group(RealtimeHub.UserGroup(customerId)).SendAsync("OrderStatusChanged", updated, ct);
        return updated;
    }

    public async Task<OrderDto> MoveToTableAsync(int orderId, int tableId, CancellationToken ct)
    {
        var order = await db.Orders.FirstOrDefaultAsync(x => x.Id == orderId && !x.IsDeleted, ct) ?? throw new AppException("Không tìm thấy đơn hàng.", 404);
        if (order.Status is "Completed" or "Cancelled") throw new AppException("Không thể chuyển bàn cho đơn đã kết thúc."); if (order.OrderType != "DineIn") throw new AppException("Chỉ đơn tại quán mới được chuyển bàn."); if (order.TableId == tableId) return await Map(order, ct);
        var target = await db.Tables.FirstOrDefaultAsync(x => x.Id == tableId && !x.IsDeleted && x.IsActive, ct) ?? throw new AppException("Không tìm thấy bàn mới.", 404); if (target.Status != "Available") throw new AppException("Bàn mới đang được sử dụng.");
        var old = order.TableId.HasValue ? await db.Tables.FirstOrDefaultAsync(x => x.Id == order.TableId.Value, ct) : null; if (old is not null) old.Status = "Available"; target.Status = "Occupied"; order.TableId = target.Id; order.UpdatedDate = DateTime.UtcNow;
        await db.SaveChangesAsync(ct); return await Map(order, ct);
    }

    public async Task<OrderDto> UpdateItemAsync(int orderId, int itemId, UpdateOrderItemDto request, CancellationToken ct)
    {
        var order = await db.Orders.FirstOrDefaultAsync(x => x.Id == orderId && !x.IsDeleted, ct) ?? throw new AppException("Không tìm thấy đơn hàng.", 404); if (order.Status is "Completed" or "Cancelled") throw new AppException("Không thể sửa món trong đơn đã kết thúc.");
        var item = await db.OrderItems.FirstOrDefaultAsync(x => x.Id == itemId && x.OrderId == orderId && !x.IsDeleted, ct) ?? throw new AppException("Không tìm thấy món trong đơn.", 404);
        if (request.Cancelled) { if (await db.OrderItems.CountAsync(x => x.OrderId == orderId && !x.IsDeleted && x.Id != itemId, ct) == 0) throw new AppException("Không thể hủy món cuối cùng. Hãy hủy cả đơn hàng."); item.IsDeleted = true; }
        else { if (request.Quantity.HasValue) item.Quantity = request.Quantity.Value; if (request.Note is not null) item.Note = request.Note.Trim(); }
        var active = await db.OrderItems.Where(x => x.OrderId == orderId && !x.IsDeleted).ToListAsync(ct); var gross = active.Sum(x => x.UnitPrice * x.Quantity); order.DiscountAmount = Math.Min(order.DiscountAmount, gross); order.TotalAmount = gross - order.DiscountAmount; order.UpdatedDate = DateTime.UtcNow;
        await db.SaveChangesAsync(ct); return await Map(order, ct);
    }

    public async Task<OrderDto> MergeAsync(int sourceOrderId, int targetOrderId, CancellationToken ct)
    {
        if (sourceOrderId == targetOrderId) throw new AppException("Không thể gộp đơn vào chính nó.");
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var source = await db.Orders.FirstOrDefaultAsync(x => x.Id == sourceOrderId && !x.IsDeleted, ct)
            ?? throw new AppException("Không tìm thấy đơn cần gộp.", 404);
        var target = await db.Orders.FirstOrDefaultAsync(x => x.Id == targetOrderId && !x.IsDeleted, ct)
            ?? throw new AppException("Không tìm thấy đơn đích.", 404);
        if (source.OrderType != "DineIn" || target.OrderType != "DineIn") throw new AppException("Chỉ có thể gộp đơn tại quán.");
        if (source.Status is "Completed" or "Cancelled" || target.Status is "Completed" or "Cancelled") throw new AppException("Không thể gộp đơn đã kết thúc.");
        if (!target.TableId.HasValue) throw new AppException("Đơn đích chưa có bàn.");

        var items = await db.OrderItems.Where(x => x.OrderId == source.Id && !x.IsDeleted).ToListAsync(ct);
        var sourceTableId = source.TableId;
        foreach (var item in items) item.OrderId = target.Id;
        target.TotalAmount += source.TotalAmount;
        target.DiscountAmount += source.DiscountAmount;
        target.Note = string.Join("; ", new[] { target.Note, source.Note }.Where(x => !string.IsNullOrWhiteSpace(x)));
        source.Status = "Cancelled";
        source.TotalAmount = 0;
        source.DiscountAmount = 0;
        source.TableId = null;
        source.Note = $"Đã gộp vào đơn {target.OrderCode}";
        source.UpdatedDate = DateTime.UtcNow;
        target.UpdatedDate = DateTime.UtcNow;

        if (sourceTableId.HasValue && sourceTableId != target.TableId)
        {
            var oldTable = await db.Tables.FindAsync(new object[] { sourceTableId.Value }, ct);
            if (oldTable is not null) oldTable.Status = "Available";
        }
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return await Map(target, ct);
    }

    public async Task<OrderDto> SplitItemAsync(int orderId, int itemId, SplitOrderItemDto request, CancellationToken ct)
    {
        var order = await GetEditableOrderAsync(orderId, ct);
        var item = await db.OrderItems.FirstOrDefaultAsync(x => x.Id == itemId && x.OrderId == orderId && !x.IsDeleted, ct)
            ?? throw new AppException("Không tìm thấy món trong đơn.", 404);
        if (request.Quantity >= item.Quantity) throw new AppException("Số lượng tách phải nhỏ hơn số lượng hiện tại.");

        item.Quantity -= request.Quantity;
        var copy = new OrderItem
        {
            OrderId = order.Id, DrinkId = item.DrinkId, DrinkNameSnapshot = item.DrinkNameSnapshot,
            SizeName = item.SizeName, IceLevel = item.IceLevel, SugarLevel = item.SugarLevel,
            Note = request.Note is null ? item.Note : request.Note.Trim(), Quantity = request.Quantity,
            UnitPrice = item.UnitPrice, CreatedDate = DateTime.UtcNow
        };
        db.OrderItems.Add(copy);
        await db.SaveChangesAsync(ct);
        var toppings = await db.OrderItemToppings.Where(x => x.OrderItemId == item.Id && !x.IsDeleted).ToListAsync(ct);
        db.OrderItemToppings.AddRange(toppings.Select(x => new OrderItemTopping
        {
            OrderItemId = copy.Id, ToppingId = x.ToppingId, ToppingNameSnapshot = x.ToppingNameSnapshot,
            Price = x.Price, CreatedDate = DateTime.UtcNow
        }));
        await RecalculateAsync(order, ct);
        return await Map(order, ct);
    }

    public async Task<OrderDto> CancelItemQuantityAsync(int orderId, int itemId, CancelOrderItemQuantityDto request, CancellationToken ct)
    {
        var order = await GetEditableOrderAsync(orderId, ct);
        var item = await db.OrderItems.FirstOrDefaultAsync(x => x.Id == itemId && x.OrderId == orderId && !x.IsDeleted, ct)
            ?? throw new AppException("Không tìm thấy món trong đơn.", 404);
        if (request.Quantity > item.Quantity) throw new AppException("Số lượng hủy vượt quá số lượng đang có.");
        item.Quantity -= request.Quantity;
        if (item.Quantity == 0) item.IsDeleted = true;
        await RecalculateAsync(order, ct);
        if (!await db.OrderItems.AnyAsync(x => x.OrderId == orderId && !x.IsDeleted, ct))
        {
            order.Status = "Cancelled";
            if (order.TableId.HasValue)
            {
                var table = await db.Tables.FindAsync(new object[] { order.TableId.Value }, ct);
                if (table is not null) table.Status = "Available";
            }
        }
        await db.SaveChangesAsync(ct);
        return await Map(order, ct);
    }

    public async Task<OrderBillPrintDto> GetBillPrintAsync(int orderId, CancellationToken ct)
    {
        var order = await db.Orders.AsNoTracking().FirstOrDefaultAsync(x => x.Id == orderId && !x.IsDeleted, ct)
            ?? throw new AppException("Không tìm thấy đơn hàng.", 404);
        var items = await PrintItemsAsync(order, ct);
        return new OrderBillPrintDto
        {
            OrderCode = order.OrderCode, TableName = order.TableId.HasValue
                ? await db.Tables.AsNoTracking().Where(x => x.Id == order.TableId).Select(x => x.TableName).FirstOrDefaultAsync(ct) : null,
            OrderDate = order.OrderDate, Items = items,
            Subtotal = items.Sum(x => x.LineTotal), DiscountAmount = order.DiscountAmount,
            TotalAmount = order.TotalAmount, PaymentMethod = order.PaymentMethod,
            PaymentStatus = order.PaymentStatus, Note = order.Note
        };
    }

    public async Task<IReadOnlyList<CupLabelPrintDto>> GetCupLabelsPrintAsync(int orderId, CancellationToken ct)
    {
        var order = await db.Orders.AsNoTracking().FirstOrDefaultAsync(x => x.Id == orderId && !x.IsDeleted, ct)
            ?? throw new AppException("Không tìm thấy đơn hàng.", 404);
        var items = await PrintItemsAsync(order, ct);
        return items.SelectMany(item => Enumerable.Range(0, item.Quantity).Select(_ => new CupLabelPrintDto
        {
            ItemId = item.ItemId, OrderCode = order.OrderCode, DrinkName = item.DrinkName,
            SizeName = item.SizeName, IceLevel = item.IceLevel, SugarLevel = item.SugarLevel,
            Toppings = item.Toppings, Note = item.Note
        })).ToList();
    }

    private async Task<Order> GetEditableOrderAsync(int orderId, CancellationToken ct)
    {
        var order = await db.Orders.FirstOrDefaultAsync(x => x.Id == orderId && !x.IsDeleted, ct)
            ?? throw new AppException("Không tìm thấy đơn hàng.", 404);
        if (order.Status is "Completed" or "Cancelled") throw new AppException("Không thể sửa món trong đơn đã kết thúc.");
        return order;
    }

    private async Task RecalculateAsync(Order order, CancellationToken ct)
    {
        var active = await db.OrderItems.Where(x => x.OrderId == order.Id && !x.IsDeleted).ToListAsync(ct);
        var gross = active.Sum(x => x.UnitPrice * x.Quantity);
        order.DiscountAmount = Math.Min(order.DiscountAmount, gross);
        order.TotalAmount = gross - order.DiscountAmount;
        order.UpdatedDate = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
    }

    private async Task<List<PrintOrderItemDto>> PrintItemsAsync(Order order, CancellationToken ct)
    {
        var items = await db.OrderItems.AsNoTracking().Where(x => x.OrderId == order.Id && !x.IsDeleted).ToListAsync(ct);
        var toppings = await db.OrderItemToppings.AsNoTracking().Where(x => items.Select(i => i.Id).Contains(x.OrderItemId) && !x.IsDeleted).ToListAsync(ct);
        return items.Select(x => new PrintOrderItemDto
        {
            ItemId = x.Id, DrinkName = x.DrinkNameSnapshot, SizeName = x.SizeName,
            IceLevel = x.IceLevel, SugarLevel = x.SugarLevel, Note = x.Note,
            Quantity = x.Quantity, UnitPrice = x.UnitPrice, LineTotal = x.UnitPrice * x.Quantity,
            Toppings = toppings.Where(t => t.OrderItemId == x.Id).Select(t => t.ToppingNameSnapshot).ToList()
        }).ToList();
    }

    private async Task<List<CreateOrderItemDto>> CartItems(int uid, CancellationToken ct) => await db.CartItems.Where(x => x.UserId == uid && !x.IsDeleted).Select(x => new CreateOrderItemDto { DrinkId = x.DrinkId, SizeName = x.SizeName, IceLevel = x.IceLevel, SugarLevel = x.SugarLevel, Quantity = x.Quantity, ToppingIds = db.CartItemToppings.Where(t => t.CartItemId == x.Id && !t.IsDeleted).Select(t => t.ToppingId).ToList() }).ToListAsync(ct);
    private async Task<IReadOnlyList<OrderDto>> List(string? status, int? uid, bool all, CancellationToken ct) { var q = db.Orders.AsNoTracking().Where(x => !x.IsDeleted && (!uid.HasValue || x.UserId == uid) && (!all || string.IsNullOrWhiteSpace(status) || x.Status == status)); var xs = await q.OrderByDescending(x => x.Id).ToListAsync(ct); var result = new List<OrderDto>(xs.Count); foreach (var x in xs) result.Add(await Map(x, ct)); return result; }
    private async Task<OrderDto> Map(Order o, CancellationToken ct) { var its = await db.OrderItems.AsNoTracking().Where(x => x.OrderId == o.Id && !x.IsDeleted).ToListAsync(ct); var tops = await db.OrderItemToppings.AsNoTracking().Where(x => its.Select(i => i.Id).Contains(x.OrderItemId) && !x.IsDeleted).ToListAsync(ct); var table = o.TableId.HasValue ? await db.Tables.AsNoTracking().FirstOrDefaultAsync(x => x.Id == o.TableId, ct) : null; return new OrderDto { Id = o.Id, UserId = o.UserId, TableId = o.TableId, TableName = table?.TableName, OrderCode = o.OrderCode, OrderType = o.OrderType, OrderDate = o.OrderDate, TotalAmount = o.TotalAmount, VoucherCode = o.VoucherCodeSnapshot, DiscountAmount = o.DiscountAmount, Status = o.Status, PaymentMethod = o.PaymentMethod, PaymentStatus = o.PaymentStatus, ReceiverName = o.ReceiverName, ReceiverPhone = o.ReceiverPhone, ShippingAddress = o.ShippingAddress, Note = o.Note, Items = its.Select(i => new OrderItemDto { Id = i.Id, DrinkId = i.DrinkId, DrinkNameSnapshot = i.DrinkNameSnapshot, SizeName = i.SizeName, IceLevel = i.IceLevel, SugarLevel = i.SugarLevel, Note = i.Note, Quantity = i.Quantity, UnitPrice = i.UnitPrice, Toppings = tops.Where(t => t.OrderItemId == i.Id).Select(t => new OrderItemToppingDto { ToppingId = t.ToppingId, ToppingNameSnapshot = t.ToppingNameSnapshot, Price = t.Price }).ToList() }).ToList() }; }
}
