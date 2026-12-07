namespace NhaMinh.API.Entities
{
    public class CartItemTopping
    {
        public int Id { get; set; }
        public int CartItemId { get; set; }
        public int ToppingId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
    }
}

