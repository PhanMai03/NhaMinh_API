using System.ComponentModel.DataAnnotations;
namespace NhaMinh.API.DTOs;
/// <summary>Thông tin danh mục.</summary>
public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}
/// <summary>Dữ liệu lưu danh mục.</summary>
public class UpsertCategoryDto
{
    [Required]
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public int? Id { get; set; }
}
