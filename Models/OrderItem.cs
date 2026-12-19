namespace NhaMinh.API.Entities
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int DrinkId { get; set; }
        public string DrinkNameSnapshot { get; set; } = string.Empty;
        public string SizeName { get; set; } = string.Empty;
        public string IceLevel { get; set; } = string.Empty;
        public string SugarLevel { get; set; } = string.Empty;
        public string? Note { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
    }
}

