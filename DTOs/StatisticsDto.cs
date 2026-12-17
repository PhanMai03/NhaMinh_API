namespace NhaMinh.API.DTOs;

public sealed class DashboardStatisticsDto
{
    public decimal TotalRevenue { get; set; }
    public int TotalOrders { get; set; }
    public int CancelledOrders { get; set; }
    public decimal AverageOrderValue { get; set; }
    public decimal CashRevenue { get; set; }
    public decimal TransferRevenue { get; set; }
    public decimal TotalIngredientCost { get; set; }
    public decimal TotalOperatingCost { get; set; }
    public decimal TotalExpense { get; set; }
    public decimal NetProfit { get; set; }
    public List<DailyRevenueDto> DailyRevenues { get; set; } = new();
    public List<TopProductDto> TopProducts { get; set; } = new();
    public List<CategoryRevenueDto> CategoryRevenues { get; set; } = new();
}
public sealed class DailyRevenueDto { public DateTime Date { get; set; } public decimal Revenue { get; set; } public decimal Expense { get; set; } }
public sealed class TopProductDto { public int ProductId { get; set; } public string ProductName { get; set; } = string.Empty; public int TotalQuantitySold { get; set; } public decimal TotalRevenue { get; set; } }
public sealed class CategoryRevenueDto { public string CategoryName { get; set; } = string.Empty; public int TotalQuantitySold { get; set; } public decimal TotalRevenue { get; set; } public decimal Percentage { get; set; } }
