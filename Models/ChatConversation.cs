namespace NhaMinh.API.Entities;

public class ChatConversation
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int? StaffId { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedDate { get; set; }
    public bool IsClosed { get; set; }
}
