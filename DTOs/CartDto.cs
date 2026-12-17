using System.ComponentModel.DataAnnotations;

namespace NhaMinh.API.DTOs;

/// <summary>Thông tin topping trong giỏ hàng.</summary>
public class CartItemToppingDto
{
    public int ToppingId { get; set; }
    public string ToppingName { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

/// <summary>Thông tin một dòng món trong giỏ hàng.</summary>
public class CartItemDto
{
    public int Id { get; set; }
    public int DrinkId { get; set; }
    public string DrinkName { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public string SizeName { get; set; } = "M";
    public string IceLevel { get; set; } = "100%";
    public string SugarLevel { get; set; } = "100%";
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
    public List<CartItemToppingDto> Toppings { get; set; } = new();
}

/// <summary>Tổng quan giỏ hàng của người dùng.</summary>
public class CartSummaryDto
{
    public List<CartItemDto> Items { get; set; } = new();
    public int TotalQuantity { get; set; }
    public decimal TotalAmount { get; set; }
}

/// <summary>Dữ liệu thêm món vào giỏ hàng.</summary>
public class AddCartItemDto
{
    [Required]
    public int DrinkId { get; set; }
    public string SizeName { get; set; } = "M";
    public string IceLevel { get; set; } = "100%";
    public string SugarLevel { get; set; } = "100%";
    [Range(1, 99)]
    public int Quantity { get; set; } = 1;
    public List<int> ToppingIds { get; set; } = new();
}

/// <summary>Dữ liệu cập nhật số lượng món trong giỏ hàng.</summary>
public class UpdateCartItemQuantityDto
{
    [Range(1, 99)]
    public int Quantity { get; set; }
}
