using System.ComponentModel.DataAnnotations;

namespace NhaMinh.API.DTOs;

public sealed class ExpenseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Quantity { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime ExpenseDate { get; set; }
    public string? Note { get; set; }
}

public sealed class UpsertExpenseDto
{
    [Required, MaxLength(200)] public string Title { get; set; } = string.Empty;
    [Required] public string Category { get; set; } = string.Empty;
    [Required, MaxLength(100)] public string Quantity { get; set; } = string.Empty;
    [Range(typeof(decimal), "0.01", "999999999999")] public decimal Amount { get; set; }
    public DateTime ExpenseDate { get; set; } = DateTime.Today;
    [MaxLength(1000)] public string? Note { get; set; }
}
