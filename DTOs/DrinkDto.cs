using System.ComponentModel.DataAnnotations;
namespace NhaMinh.API.DTOs;
/// <summary>Thông tin kích cỡ món nước.</summary>
public class DrinkSizeDto
{
    public int Id { get; set; }
    public string SizeName { get; set; } = string.Empty;
    public decimal ExtraPrice { get; set; }
}
/// <summary>Dữ liệu kích cỡ món nước.</summary>
public class UpsertDrinkSizeDto
{
    [Required]
    public string SizeName { get; set; } = string.Empty;
    public decimal ExtraPrice { get; set; }
}
/// <summary>Thông tin món nước.</summary>
public class DrinkDto
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal BasePrice { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsAvailable { get; set; }
    public decimal AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public List<DrinkSizeDto> Sizes { get; set; } = new();
}
/// <summary>Dữ liệu lưu món nước.</summary>
public class UpsertDrinkDto
{
    [Required]
    public int CategoryId { get; set; }
    [Required]
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    [Range(0, 10000000)]
    public decimal BasePrice { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsAvailable { get; set; } = true;
    public List<UpsertDrinkSizeDto> Sizes { get; set; } = new();
    public int? Id { get; set; }
}
