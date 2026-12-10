using Dapper;
using NhaMinh.API.Data;
using NhaMinh.API.DTOs;
using NhaMinh.API.Entities;
using NhaMinh.API.Interfaces;

namespace NhaMinh.API.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly DbConnectionFactory _factory;

    public OrderRepository(DbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<OrderDto> CreateAsync(Order order, IReadOnlyList<(OrderItem Item, IReadOnlyList<OrderItemTopping> Toppings)> items, CancellationToken ct)
    {
        using var c = _factory.CreateConnection();
        c.Open();
        using var tx = c.BeginTransaction();
        try
        {
            const string insertOrderSql = @"
INSERT INTO TBL_ORDERS(USER_ID, TABLE_ID, ORDER_CODE, ORDER_TYPE, ORDER_DATE, TOTAL_AMOUNT, STATUS, PAYMENT_METHOD, PAYMENT_STATUS, RECEIVER_NAME, RECEIVER_PHONE, SHIPPING_ADDRESS, NOTE, CREATED_DATE, IS_DELETED)
VALUES(@UserId, @TableId, @OrderCode, @OrderType, @OrderDate, @TotalAmount, @Status, @PaymentMethod, @PaymentStatus, @ReceiverName, @ReceiverPhone, @ShippingAddress, @Note, GETDATE(), 0);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            order.Id = await c.ExecuteScalarAsync<int>(new CommandDefinition(insertOrderSql, order, tx, cancellationToken: ct));

            foreach (var (item, toppings) in items)
            {
                item.OrderId = order.Id;
                const string insertItemSql = @"
INSERT INTO TBL_ORDER_ITEMS(ORDER_ID, DRINK_ID, DRINK_NAME_SNAPSHOT, SIZE_NAME, ICE_LEVEL, SUGAR_LEVEL, QUANTITY, UNIT_PRICE, CREATED_DATE, IS_DELETED)
VALUES(@OrderId, @DrinkId, @DrinkNameSnapshot, @SizeName, @IceLevel, @SugarLevel, @Quantity, @UnitPrice, GETDATE(), 0);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

                item.Id = await c.ExecuteScalarAsync<int>(new CommandDefinition(insertItemSql, item, tx, cancellationToken: ct));

                foreach (var topping in toppings)
                {
                    topping.OrderItemId = item.Id;
                    const string insertToppingSql = @"
INSERT INTO TBL_ORDER_ITEM_TOPPINGS(ORDER_ITEM_ID, TOPPING_ID, TOPPING_NAME_SNAPSHOT, PRICE, CREATED_DATE, IS_DELETED)
VALUES(@OrderItemId, @ToppingId, @ToppingNameSnapshot, @Price, GETDATE(), 0);";
                    await c.ExecuteAsync(new CommandDefinition(insertToppingSql, topping, tx, cancellationToken: ct));
                }
            }

            tx.Commit();
            return (await GetByIdAsync(order.Id, ct))!;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public async Task<IReadOnlyList<OrderDto>> GetByUserIdAsync(int userId, CancellationToken ct)
    {
        const string sql = @"
SELECT o.*, t.TABLE_NAME
FROM TBL_ORDERS o
LEFT JOIN TBL_TABLES t ON t.ID = o.TABLE_ID AND t.IS_DELETED = 0
WHERE o.USER_ID = @UserId AND o.IS_DELETED = 0
ORDER BY o.ID DESC;

SELECT oi.*
FROM TBL_ORDER_ITEMS oi
JOIN TBL_ORDERS o ON o.ID = oi.ORDER_ID
WHERE o.USER_ID = @UserId AND o.IS_DELETED = 0 AND oi.IS_DELETED = 0;

SELECT oit.*
FROM TBL_ORDER_ITEM_TOPPINGS oit
JOIN TBL_ORDER_ITEMS oi ON oi.ID = oit.ORDER_ITEM_ID
JOIN TBL_ORDERS o ON o.ID = oi.ORDER_ID
WHERE o.USER_ID = @UserId AND o.IS_DELETED = 0 AND oi.IS_DELETED = 0 AND oit.IS_DELETED = 0;";

        using var c = _factory.CreateConnection();
        using var multi = await c.QueryMultipleAsync(new CommandDefinition(sql, new { UserId = userId }, cancellationToken: ct));
        return await ReadOrdersAsync(multi);
    }

    public async Task<IReadOnlyList<OrderDto>> GetAllAsync(string? status, CancellationToken ct)
    {
        var filter = string.IsNullOrWhiteSpace(status) ? "" : " AND o.STATUS = @Status";
        var sql = $@"
SELECT o.*, t.TABLE_NAME
FROM TBL_ORDERS o
LEFT JOIN TBL_TABLES t ON t.ID = o.TABLE_ID AND t.IS_DELETED = 0
WHERE o.IS_DELETED = 0{filter}
ORDER BY o.ID DESC;

SELECT oi.*
FROM TBL_ORDER_ITEMS oi
JOIN TBL_ORDERS o ON o.ID = oi.ORDER_ID
WHERE o.IS_DELETED = 0{filter} AND oi.IS_DELETED = 0;

SELECT oit.*
FROM TBL_ORDER_ITEM_TOPPINGS oit
JOIN TBL_ORDER_ITEMS oi ON oi.ID = oit.ORDER_ITEM_ID
JOIN TBL_ORDERS o ON o.ID = oi.ORDER_ID
WHERE o.IS_DELETED = 0{filter} AND oi.IS_DELETED = 0 AND oit.IS_DELETED = 0;";

        using var c = _factory.CreateConnection();
        using var multi = await c.QueryMultipleAsync(new CommandDefinition(sql, new { Status = status?.Trim() }, cancellationToken: ct));
        return await ReadOrdersAsync(multi);
    }

    public async Task<OrderDto?> GetByIdAsync(int id, CancellationToken ct)
    {
        const string sql = @"
SELECT TOP 1 o.*, t.TABLE_NAME
FROM TBL_ORDERS o
LEFT JOIN TBL_TABLES t ON t.ID = o.TABLE_ID AND t.IS_DELETED = 0
WHERE o.ID = @Id AND o.IS_DELETED = 0;

SELECT oi.*
FROM TBL_ORDER_ITEMS oi
WHERE oi.ORDER_ID = @Id AND oi.IS_DELETED = 0;

SELECT oit.*
FROM TBL_ORDER_ITEM_TOPPINGS oit
JOIN TBL_ORDER_ITEMS oi ON oi.ID = oit.ORDER_ITEM_ID
WHERE oi.ORDER_ID = @Id AND oi.IS_DELETED = 0 AND oit.IS_DELETED = 0;";

        using var c = _factory.CreateConnection();
        using var multi = await c.QueryMultipleAsync(new CommandDefinition(sql, new { Id = id }, cancellationToken: ct));
        var orders = await ReadOrdersAsync(multi);
        return orders.FirstOrDefault();
    }

    public async Task<bool> UpdateStatusAsync(int id, string status, string? paymentStatus, CancellationToken ct)
    {
        using var c = _factory.CreateConnection();
        const string sql = @"
UPDATE TBL_ORDERS
SET STATUS = @Status,
    PAYMENT_STATUS = COALESCE(@PaymentStatus, PAYMENT_STATUS),
    UPDATED_DATE = GETDATE()
WHERE ID = @Id AND IS_DELETED = 0;";
        return await c.ExecuteAsync(new CommandDefinition(sql, new { Id = id, Status = status, PaymentStatus = paymentStatus }, cancellationToken: ct)) > 0;
    }

    private static async Task<IReadOnlyList<OrderDto>> ReadOrdersAsync(SqlMapper.GridReader multi)
    {
        var orders = (await multi.ReadAsync<OrderRow>()).ToList();
        var items = (await multi.ReadAsync<OrderItem>()).ToList();
        var toppings = (await multi.ReadAsync<OrderItemTopping>()).ToLookup(x => x.OrderItemId);

        var itemsByOrder = items.ToLookup(x => x.OrderId);

        return orders.Select(o => new OrderDto
        {
            Id = o.Id,
            UserId = o.UserId,
            TableId = o.TableId,
            TableName = o.TableName,
            OrderCode = o.OrderCode,
            OrderType = o.OrderType,
            OrderDate = o.OrderDate,
            TotalAmount = o.TotalAmount,
            Status = o.Status,
            PaymentMethod = o.PaymentMethod,
            PaymentStatus = o.PaymentStatus,
            ReceiverName = o.ReceiverName,
            ReceiverPhone = o.ReceiverPhone,
            ShippingAddress = o.ShippingAddress,
            Note = o.Note,
            Items = itemsByOrder[o.Id].Select(i => new OrderItemDto
            {
                Id = i.Id,
                DrinkId = i.DrinkId,
                DrinkNameSnapshot = i.DrinkNameSnapshot,
                SizeName = i.SizeName,
                IceLevel = i.IceLevel,
                SugarLevel = i.SugarLevel,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                Toppings = toppings[i.Id].Select(t => new OrderItemToppingDto
                {
                    ToppingId = t.ToppingId,
                    ToppingNameSnapshot = t.ToppingNameSnapshot,
                    Price = t.Price
                }).ToList()
            }).ToList()
        }).ToList();
    }

    private sealed class OrderRow : Order
    {
        public string? TableName { get; set; }
    }
}
