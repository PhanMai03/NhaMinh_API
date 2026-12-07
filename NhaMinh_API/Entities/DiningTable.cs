namespace NhaMinh.API.Entities
{
    public class DiningTable
    {
        public int Id { get; set; }
        public string TableName { get; set; } = string.Empty;
        public string Status { get; set; } = "Available";
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
    }
}

