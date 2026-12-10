using NhaMinh.API.DTOs;
using NhaMinh.API.Entities;
using NhaMinh.API.Interfaces;

namespace NhaMinh.API.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cart;
    private readonly IDrinkRepository _drinks;
    private readonly IToppingRepository _toppings;

    public CartService(ICartRepository cart, IDrinkRepository drinks, IToppingRepository toppings)
    {
        _cart = cart;
        _drinks = drinks;
        _toppings = toppings;
    }

    public async Task<CartSummaryDto> GetCartAsync(int userId, CancellationToken ct)
    {
        var items = (await _cart.GetByUserIdAsync(userId, ct)).ToList();
        return new CartSummaryDto
        {
            Items = items,
            TotalQuantity = items.Sum(x => x.Quantity),
            TotalAmount = items.Sum(x => x.LineTotal)
        };
    }

    public async Task<CartSummaryDto> AddItemAsync(int userId, AddCartItemDto request, CancellationToken ct)
    {
        var drink = await _drinks.GetByIdAsync(request.DrinkId, ct) ?? throw new AppException("Không tìm thấy món nước.", 404);
        if (!drink.IsAvailable) throw new AppException("Món nước hiện đang tạm ngưng phục vụ.");

        var normalizedSize = string.IsNullOrWhiteSpace(request.SizeName) ? "M" : request.SizeName.Trim().ToUpperInvariant();
        if (drink.Sizes.Count > 0 && !drink.Sizes.Any(s => s.SizeName.Equals(normalizedSize, StringComparison.OrdinalIgnoreCase)))
            throw new AppException("Kích cỡ món nước không hợp lệ.");

        var toppingIds = request.ToppingIds?.Distinct().ToList() ?? new List<int>();
        if (toppingIds.Count > 0)
        {
            var allToppings = (await _toppings.GetAllAsync(true, ct)).ToDictionary(t => t.Id);
            foreach (var tid in toppingIds)
            {
                if (!allToppings.ContainsKey(tid))
                    throw new AppException($"Topping #{tid} không tồn tại hoặc tạm ngưng.");
            }
        }

        var item = new CartItem
        {
            UserId = userId,
            DrinkId = request.DrinkId,
            SizeName = normalizedSize,
            IceLevel = string.IsNullOrWhiteSpace(request.IceLevel) ? "100%" : request.IceLevel.Trim(),
            SugarLevel = string.IsNullOrWhiteSpace(request.SugarLevel) ? "100%" : request.SugarLevel.Trim(),
            Quantity = request.Quantity
        };

        await _cart.AddItemAsync(item, toppingIds, ct);
        return await GetCartAsync(userId, ct);
    }

    public async Task UpdateQuantityAsync(int userId, int itemId, int quantity, CancellationToken ct)
    {
        if (quantity < 1 || quantity > 99) throw new AppException("Số lượng phải từ 1 đến 99.");
        if (!await _cart.UpdateQuantityAsync(itemId, userId, quantity, ct))
            throw new AppException("Không tìm thấy món trong giỏ hàng.", 404);
    }

    public async Task RemoveItemAsync(int userId, int itemId, CancellationToken ct)
    {
        if (!await _cart.SoftDeleteItemAsync(itemId, userId, ct))
            throw new AppException("Không tìm thấy món trong giỏ hàng.", 404);
    }

    public Task ClearCartAsync(int userId, CancellationToken ct)
    {
        return _cart.ClearByUserIdAsync(userId, ct);
    }
}
