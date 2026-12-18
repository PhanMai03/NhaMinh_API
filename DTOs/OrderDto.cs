using System.ComponentModel.DataAnnotations;

namespace NhaMinh.API.DTOs;

/// <summary>Thông tin topping trong chi tiết đơn hàng.</summary>
public class OrderItemToppingDto
{
    public int ToppingId { get; set; }
    public string ToppingNameSnapshot { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

/// <summary>Thông tin món trong đơn hàng.</summary>
public class OrderItemDto
{
    public int Id { get; set; }
    public int DrinkId { get; set; }
    public string DrinkNameSnapshot { get; set; } = string.Empty;
    public string SizeName { get; set; } = string.Empty;
    public string IceLevel { get; set; } = string.Empty;
    public string SugarLevel { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public List<OrderItemToppingDto> Toppings { get; set; } = new();
}

/// <summary>Thông tin đơn hàng.</summary>
public class OrderDto
{
    public int Id { get; set; }
    public int? UserId { get; set; }
    public int? TableId { get; set; }
    public string? TableName { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public string OrderType { get; set; } = "DineIn";
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string? VoucherCode { get; set; }
    public decimal DiscountAmount { get; set; }
    public string Status { get; set; } = "Pending";
    public string PaymentMethod { get; set; } = "Cash";
    public string PaymentStatus { get; set; } = "Unpaid";
    public string? ReceiverName { get; set; }
    public string? ReceiverPhone { get; set; }
    public string? ShippingAddress { get; set; }
    public string? Note { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
}

/// <summary>Dữ liệu một món khi đặt hàng trực tiếp.</summary>
public class CreateOrderItemDto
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

/// <summary>Dữ liệu tạo đơn hàng mới.</summary>
public class CreateOrderDto
{
    public string OrderType { get; set; } = "DineIn";
    public int? TableId { get; set; }
    public string PaymentMethod { get; set; } = "Cash";
    public string? ReceiverName { get; set; }
    public string? ReceiverPhone { get; set; }
    public string? ShippingAddress { get; set; }
    public string? Note { get; set; }
    public bool FromCart { get; set; } = true;
    public string? VoucherCode { get; set; }
    public List<CreateOrderItemDto> Items { get; set; } = new();
}

/// <summary>Dữ liệu cập nhật trạng thái đơn hàng.</summary>
public class UpdateOrderStatusDto
{
    [Required]
    public string Status { get; set; } = string.Empty;
    public string? PaymentStatus { get; set; }
}
