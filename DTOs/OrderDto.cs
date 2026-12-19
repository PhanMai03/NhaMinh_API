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
    public string? Note { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public int? ReviewId { get; set; }
    public int? ReviewRating { get; set; }
    public string? ReviewComment { get; set; }
    public DateTime? ReviewedAt { get; set; }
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
    [MaxLength(500)]
    public string? Note { get; set; }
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

/// <summary>Payload chuyển đơn hàng sang bàn khác.</summary>
public class MoveOrderTableDto
{
    [Required]
    public int TableId { get; set; }
}

/// <summary>Payload cập nhật hoặc hủy một món trong đơn đang xử lý.</summary>
public class UpdateOrderItemDto
{
    [Range(1, 99)]
    public int? Quantity { get; set; }
    [MaxLength(500)]
    public string? Note { get; set; }
    public bool Cancelled { get; set; }
}

/// <summary>Payload gộp đơn hiện tại vào một đơn đang phục vụ tại bàn khác.</summary>
public class MergeOrderDto
{
    [Required]
    public int TargetOrderId { get; set; }
}

/// <summary>Payload tách một phần số lượng của một dòng món thành dòng riêng.</summary>
public class SplitOrderItemDto
{
    [Range(1, 98)]
    public int Quantity { get; set; }
    [MaxLength(500)]
    public string? Note { get; set; }
}

/// <summary>Payload hủy một phần hoặc toàn bộ số lượng của một dòng món.</summary>
public class CancelOrderItemQuantityDto
{
    [Range(1, 99)]
    public int Quantity { get; set; } = 1;
}

/// <summary>Một dòng dùng để in trên hóa đơn hoặc tem dán ly.</summary>
public class PrintOrderItemDto
{
    public int ItemId { get; set; }
    public string DrinkName { get; set; } = string.Empty;
    public string SizeName { get; set; } = string.Empty;
    public string IceLevel { get; set; } = string.Empty;
    public string SugarLevel { get; set; } = string.Empty;
    public string? Note { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
    public List<string> Toppings { get; set; } = new();
}

/// <summary>Dữ liệu hóa đơn tính tiền ở dạng gọn để gửi tới giao diện in.</summary>
public class OrderBillPrintDto
{
    public string OrderCode { get; set; } = string.Empty;
    public string? TableName { get; set; }
    public DateTimeOffset OrderDate { get; set; }
    public List<PrintOrderItemDto> Items { get; set; } = new();
    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public string? Note { get; set; }
}

/// <summary>Một tem dán ly, được lặp theo số lượng món cần pha.</summary>
public class CupLabelPrintDto
{
    public int ItemId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public string DrinkName { get; set; } = string.Empty;
    public string SizeName { get; set; } = string.Empty;
    public string IceLevel { get; set; } = string.Empty;
    public string SugarLevel { get; set; } = string.Empty;
    public List<string> Toppings { get; set; } = new();
    public string? Note { get; set; }
}
