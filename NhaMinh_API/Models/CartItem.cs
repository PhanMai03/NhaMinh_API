namespace NhaMinh.API.Entities
{
    public class CartItem
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int DrinkId { get; set; }
        public string SizeName { get; set; } = "M";
        public string IceLevel { get; set; } = "100%";
        public string SugarLevel { get; set; } = "100%";
        public int Quantity { get; set; } = 1;
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
    }
}

