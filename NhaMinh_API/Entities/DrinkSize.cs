namespace NhaMinh.API.Entities
{
    public class DrinkSize
    {
        public int Id { get; set; }
        public int DrinkId { get; set; }
        public string SizeName { get; set; } = string.Empty;
        public decimal ExtraPrice { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
    }
}

