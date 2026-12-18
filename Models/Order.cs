namespace NhaMinh.API.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public int? TableId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public string OrderType { get; set; } = "DineIn";
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public int? VoucherId { get; set; }
        public string? VoucherCodeSnapshot { get; set; }
        public decimal DiscountAmount { get; set; }
        public string Status { get; set; } = "Pending";
        public string PaymentMethod { get; set; } = "Cash";
        public string PaymentStatus { get; set; } = "Unpaid";
        public string? ReceiverName { get; set; }
        public string? ReceiverPhone { get; set; }
        public string? ShippingAddress { get; set; }
        public string? Note { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
    }
}

