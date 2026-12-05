using System.ComponentModel.DataAnnotations.Schema;

namespace NhaMinh.Api.Entities;

public class Drink
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal BasePrice { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsAvailable { get; set; } = true;

    // Khóa ngoại nối sang bảng Category
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}