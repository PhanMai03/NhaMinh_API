using Dapper;
using NhaMinh.API.Data;
using NhaMinh.API.DTOs;
using NhaMinh.API.Entities;
using NhaMinh.API.Interfaces;

namespace NhaMinh.API.Repositories;

public class CartRepository : ICartRepository
{
    private readonly DbConnectionFactory _factory;

    public CartRepository(DbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<IReadOnlyList<CartItemDto>> GetByUserIdAsync(int userId, CancellationToken ct)
    {
        const string sql = @"
SELECT ci.ID, ci.DRINK_ID, d.NAME AS DrinkName, d.IMAGE_URL, ci.SIZE_NAME, ci.ICE_LEVEL, ci.SUGAR_LEVEL, ci.QUANTITY,
       (d.BASE_PRICE + ISNULL(ds.EXTRA_PRICE, 0)) AS BaseUnitPrice
FROM TBL_CART_ITEMS ci
JOIN TBL_DRINKS d ON d.ID = ci.DRINK_ID AND d.IS_DELETED = 0
LEFT JOIN TBL_DRINK_SIZES ds ON ds.DRINK_ID = ci.DRINK_ID AND UPPER(ds.SIZE_NAME) = UPPER(ci.SIZE_NAME) AND ds.IS_DELETED = 0
WHERE ci.USER_ID = @UserId AND ci.IS_DELETED = 0
ORDER BY ci.ID DESC;

SELECT cit.CART_ITEM_ID, cit.TOPPING_ID, t.NAME AS ToppingName, t.PRICE
FROM TBL_CART_ITEM_TOPPINGS cit
JOIN TBL_CART_ITEMS ci ON ci.ID = cit.CART_ITEM_ID
JOIN TBL_TOPPINGS t ON t.ID = cit.TOPPING_ID AND t.IS_DELETED = 0
WHERE ci.USER_ID = @UserId AND ci.IS_DELETED = 0 AND cit.IS_DELETED = 0;";

        using var c = _factory.CreateConnection();
        using var multi = await c.QueryMultipleAsync(new CommandDefinition(sql, new { UserId = userId }, cancellationToken: ct));

        var rows = (await multi.ReadAsync<CartItemRow>()).ToList();
        var toppings = (await multi.ReadAsync<CartToppingRow>()).ToLookup(x => x.CartItemId);

        return rows.Select(row =>
        {
            var itemToppings = toppings[row.Id]
                .Select(t => new CartItemToppingDto { ToppingId = t.ToppingId, ToppingName = t.ToppingName, Price = t.Price })
                .ToList();
            var unitPrice = row.BaseUnitPrice + itemToppings.Sum(t => t.Price);
            return new CartItemDto
            {
                Id = row.Id,
                DrinkId = row.DrinkId,
                DrinkName = row.DrinkName,
                ImageUrl = row.ImageUrl,
                SizeName = row.SizeName,
                IceLevel = row.IceLevel,
                SugarLevel = row.SugarLevel,
                Quantity = row.Quantity,
                UnitPrice = unitPrice,
                LineTotal = unitPrice * row.Quantity,
                Toppings = itemToppings
            };
        }).ToList();
    }

    public async Task<int> AddItemAsync(CartItem item, IReadOnlyList<int> toppingIds, CancellationToken ct)
    {
        using var c = _factory.CreateConnection();
        c.Open();
        using var tx = c.BeginTransaction();
        try
        {
            const string insertItemSql = @"
INSERT INTO TBL_CART_ITEMS(USER_ID, DRINK_ID, SIZE_NAME, ICE_LEVEL, SUGAR_LEVEL, QUANTITY, CREATED_DATE, IS_DELETED)
VALUES(@UserId, @DrinkId, @SizeName, @IceLevel, @SugarLevel, @Quantity, GETDATE(), 0);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            var cartItemId = await c.ExecuteScalarAsync<int>(new CommandDefinition(insertItemSql, item, tx, cancellationToken: ct));

            foreach (var toppingId in toppingIds.Distinct())
            {
                const string insertToppingSql = @"
INSERT INTO TBL_CART_ITEM_TOPPINGS(CART_ITEM_ID, TOPPING_ID, CREATED_DATE, IS_DELETED)
VALUES(@CartItemId, @ToppingId, GETDATE(), 0);";
                await c.ExecuteAsync(new CommandDefinition(insertToppingSql, new { CartItemId = cartItemId, ToppingId = toppingId }, tx, cancellationToken: ct));
            }

            tx.Commit();
            return cartItemId;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public async Task<bool> UpdateQuantityAsync(int id, int userId, int quantity, CancellationToken ct)
    {
        using var c = _factory.CreateConnection();
        const string sql = "UPDATE TBL_CART_ITEMS SET QUANTITY = @Quantity, UPDATED_DATE = GETDATE() WHERE ID = @Id AND USER_ID = @UserId AND IS_DELETED = 0";
        return await c.ExecuteAsync(new CommandDefinition(sql, new { Id = id, UserId = userId, Quantity = quantity }, cancellationToken: ct)) > 0;
    }

    public async Task<bool> SoftDeleteItemAsync(int id, int userId, CancellationToken ct)
    {
        using var c = _factory.CreateConnection();
        const string sql = @"
UPDATE TBL_CART_ITEMS SET IS_DELETED = 1, UPDATED_DATE = GETDATE() WHERE ID = @Id AND USER_ID = @UserId AND IS_DELETED = 0;
UPDATE TBL_CART_ITEM_TOPPINGS SET IS_DELETED = 1, UPDATED_DATE = GETDATE() WHERE CART_ITEM_ID = @Id AND IS_DELETED = 0;";
        return await c.ExecuteAsync(new CommandDefinition(sql, new { Id = id, UserId = userId }, cancellationToken: ct)) > 0;
    }

    public async Task ClearByUserIdAsync(int userId, CancellationToken ct)
    {
        using var c = _factory.CreateConnection();
        const string sql = @"
UPDATE TBL_CART_ITEM_TOPPINGS
SET IS_DELETED = 1, UPDATED_DATE = GETDATE()
WHERE CART_ITEM_ID IN (SELECT ID FROM TBL_CART_ITEMS WHERE USER_ID = @UserId AND IS_DELETED = 0) AND IS_DELETED = 0;

UPDATE TBL_CART_ITEMS
SET IS_DELETED = 1, UPDATED_DATE = GETDATE()
WHERE USER_ID = @UserId AND IS_DELETED = 0;";
        await c.ExecuteAsync(new CommandDefinition(sql, new { UserId = userId }, cancellationToken: ct));
    }

    private sealed class CartItemRow
    {
        public int Id { get; set; }
        public int DrinkId { get; set; }
        public string DrinkName { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string SizeName { get; set; } = "M";
        public string IceLevel { get; set; } = "100%";
        public string SugarLevel { get; set; } = "100%";
        public int Quantity { get; set; }
        public decimal BaseUnitPrice { get; set; }
    }

    private sealed class CartToppingRow
    {
        public int CartItemId { get; set; }
        public int ToppingId { get; set; }
        public string ToppingName { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}
