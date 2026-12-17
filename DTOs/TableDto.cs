using System.ComponentModel.DataAnnotations;
namespace NhaMinh.API.DTOs;
/// <summary>Thông tin bàn.</summary>
public class TableDto
{
    public int Id { get; set; }
    public string TableName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
/// <summary>Dữ liệu lưu bàn.</summary>
public class UpsertTableDto
{
    [Required]
    public string TableName { get; set; } = string.Empty;
    public string Status { get; set; } = "Available";
    public bool IsActive { get; set; } = true;
    public int? Id { get; set; }
}
