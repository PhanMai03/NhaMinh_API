using System.ComponentModel.DataAnnotations;
namespace NhaMinh.API.DTOs;
/// <summary>Thông tin topping.</summary>
public class ToppingDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsAvailable { get; set; }
}
/// <summary>Dữ liệu lưu topping.</summary>
public class UpsertToppingDto
{
    [Required]
    public string Name { get; set; } = string.Empty;
    [Range(0, 1000000)]
    public decimal Price { get; set; }
    public bool IsAvailable { get; set; } = true;
    public int? Id { get; set; }
}
