namespace NhaMinh.API.Entities
{
    public class OrderItemTopping
    {
        public int Id { get; set; }
        public int OrderItemId { get; set; }
        public int ToppingId { get; set; }
        public string ToppingNameSnapshot { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
    }
}

