using Dapper;
using NhaMinh.API.Data;
using NhaMinh.API.DTOs;
using NhaMinh.API.Interfaces;

namespace NhaMinh.API.Repositories;

public sealed class StatisticsRepository : IStatisticsRepository
{
    private readonly DbConnectionFactory _factory;
    public StatisticsRepository(DbConnectionFactory factory) => _factory = factory;
    public async Task<DashboardStatisticsDto> GetAsync(DateTime fromDate, DateTime toDateExclusive, CancellationToken ct)
    {
        const string sql = @"
SELECT COALESCE(SUM(CASE WHEN STATUS='Completed' THEN TOTAL_AMOUNT ELSE 0 END),0) TotalRevenue,
 COUNT(CASE WHEN STATUS='Completed' THEN 1 END) TotalOrders, COUNT(CASE WHEN STATUS='Cancelled' THEN 1 END) CancelledOrders,
 COALESCE(SUM(CASE WHEN STATUS='Completed' AND PAYMENT_METHOD='Cash' THEN TOTAL_AMOUNT ELSE 0 END),0) CashRevenue,
 COALESCE(SUM(CASE WHEN STATUS='Completed' AND PAYMENT_METHOD='Transfer' THEN TOTAL_AMOUNT ELSE 0 END),0) TransferRevenue
FROM TBL_ORDERS WHERE IS_DELETED=0 AND ORDER_DATE>=@FromDate AND ORDER_DATE<@ToDate;
SELECT COALESCE(SUM(AMOUNT),0) TotalExpense, COALESCE(SUM(CASE WHEN CATEGORY IN ('Ingredient','Packaging') THEN AMOUNT ELSE 0 END),0) IngredientCost
FROM EXPENSES WHERE EXPENSE_DATE>=@FromDate AND EXPENSE_DATE<@ToDate;
SELECT CAST(ORDER_DATE AS date) Date, COALESCE(SUM(CASE WHEN STATUS='Completed' THEN TOTAL_AMOUNT ELSE 0 END),0) Revenue FROM TBL_ORDERS WHERE IS_DELETED=0 AND ORDER_DATE>=@FromDate AND ORDER_DATE<@ToDate GROUP BY CAST(ORDER_DATE AS date);
SELECT CAST(EXPENSE_DATE AS date) Date, SUM(AMOUNT) Expense FROM EXPENSES WHERE EXPENSE_DATE>=@FromDate AND EXPENSE_DATE<@ToDate GROUP BY CAST(EXPENSE_DATE AS date);
SELECT TOP 5 oi.DRINK_ID ProductId, MAX(oi.DRINK_NAME_SNAPSHOT) ProductName, SUM(oi.QUANTITY) TotalQuantitySold, SUM(oi.QUANTITY*oi.UNIT_PRICE) TotalRevenue FROM TBL_ORDER_ITEMS oi JOIN TBL_ORDERS o ON o.ID=oi.ORDER_ID WHERE o.STATUS='Completed' AND o.IS_DELETED=0 AND oi.IS_DELETED=0 AND o.ORDER_DATE>=@FromDate AND o.ORDER_DATE<@ToDate GROUP BY oi.DRINK_ID ORDER BY TotalQuantitySold DESC, TotalRevenue DESC;
SELECT COALESCE(c.NAME,'Không xác định') CategoryName, SUM(oi.QUANTITY) TotalQuantitySold, SUM(oi.QUANTITY*oi.UNIT_PRICE) TotalRevenue FROM TBL_ORDER_ITEMS oi JOIN TBL_ORDERS o ON o.ID=oi.ORDER_ID LEFT JOIN TBL_DRINKS d ON d.ID=oi.DRINK_ID LEFT JOIN TBL_CATEGORIES c ON c.ID=d.CATEGORY_ID WHERE o.STATUS='Completed' AND o.IS_DELETED=0 AND oi.IS_DELETED=0 AND o.ORDER_DATE>=@FromDate AND o.ORDER_DATE<@ToDate GROUP BY c.NAME ORDER BY TotalRevenue DESC;";
        using var c = _factory.CreateConnection(); using var m = await c.QueryMultipleAsync(new CommandDefinition(sql, new { FromDate = fromDate, ToDate = toDateExclusive }, cancellationToken: ct));
        var totals = await m.ReadSingleAsync<Totals>(); var expenses = await m.ReadSingleAsync<Expenses>(); var revenues = (await m.ReadAsync<DailyRevenueDto>()).ToDictionary(x => x.Date.Date); var dailyExpenses = (await m.ReadAsync<DailyExpense>()).ToDictionary(x => x.Date.Date, x => x.Expense); var top = (await m.ReadAsync<TopProductDto>()).ToList(); var categories = (await m.ReadAsync<CategoryRevenueDto>()).ToList();
        var result = new DashboardStatisticsDto { TotalRevenue=totals.TotalRevenue, TotalOrders=totals.TotalOrders, CancelledOrders=totals.CancelledOrders, CashRevenue=totals.CashRevenue, TransferRevenue=totals.TransferRevenue, TotalExpense=expenses.TotalExpense, TotalIngredientCost=expenses.IngredientCost, TotalOperatingCost=expenses.TotalExpense-expenses.IngredientCost, TopProducts=top, CategoryRevenues=categories };
        result.AverageOrderValue = result.TotalOrders == 0 ? 0 : result.TotalRevenue / result.TotalOrders; result.NetProfit = result.TotalRevenue - result.TotalExpense;
        for (var date = fromDate.Date; date < toDateExclusive.Date; date = date.AddDays(1)) result.DailyRevenues.Add(new DailyRevenueDto { Date=date, Revenue=revenues.GetValueOrDefault(date)?.Revenue ?? 0, Expense=dailyExpenses.GetValueOrDefault(date) });
        var categoryTotal = categories.Sum(x => x.TotalRevenue); foreach (var item in categories) item.Percentage = categoryTotal == 0 ? 0 : Math.Round(item.TotalRevenue / categoryTotal * 100, 2); return result;
    }
    private sealed class Totals { public decimal TotalRevenue { get; set; } public int TotalOrders { get; set; } public int CancelledOrders { get; set; } public decimal CashRevenue { get; set; } public decimal TransferRevenue { get; set; } }
    private sealed class Expenses { public decimal TotalExpense { get; set; } public decimal IngredientCost { get; set; } }
    private sealed class DailyExpense { public DateTime Date { get; set; } public decimal Expense { get; set; } }
}
