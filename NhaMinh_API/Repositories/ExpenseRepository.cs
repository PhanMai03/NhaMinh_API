using Dapper;
using NhaMinh.API.Data;
using NhaMinh.API.Entities;
using NhaMinh.API.Interfaces;

namespace NhaMinh.API.Repositories;

public sealed class ExpenseRepository : IExpenseRepository
{
    private readonly DbConnectionFactory _factory;
    public ExpenseRepository(DbConnectionFactory factory) => _factory = factory;

    public async Task<IReadOnlyList<Expense>> GetAllAsync(int? month, int? year, string? category, CancellationToken ct)
    {
        const string sql = "SELECT ID, TITLE, CATEGORY, QUANTITY, AMOUNT, EXPENSE_DATE AS ExpenseDate, NOTE FROM EXPENSES WHERE (@Month IS NULL OR MONTH(EXPENSE_DATE)=@Month) AND (@Year IS NULL OR YEAR(EXPENSE_DATE)=@Year) AND (@Category IS NULL OR CATEGORY=@Category) ORDER BY EXPENSE_DATE DESC, ID DESC";
        using var c = _factory.CreateConnection();
        return (await c.QueryAsync<Expense>(new CommandDefinition(sql, new { Month = month, Year = year, Category = string.IsNullOrWhiteSpace(category) ? null : category.Trim() }, cancellationToken: ct))).ToList();
    }
    public async Task<Expense?> GetByIdAsync(int id, CancellationToken ct) { using var c = _factory.CreateConnection(); return await c.QueryFirstOrDefaultAsync<Expense>(new CommandDefinition("SELECT ID, TITLE, CATEGORY, QUANTITY, AMOUNT, EXPENSE_DATE AS ExpenseDate, NOTE FROM EXPENSES WHERE ID=@Id", new { Id = id }, cancellationToken: ct)); }
    public async Task<int> CreateAsync(Expense expense, CancellationToken ct) { using var c = _factory.CreateConnection(); return await c.ExecuteScalarAsync<int>(new CommandDefinition("INSERT INTO EXPENSES(TITLE,CATEGORY,QUANTITY,AMOUNT,EXPENSE_DATE,NOTE) VALUES(@Title,@Category,@Quantity,@Amount,@ExpenseDate,@Note); SELECT CAST(SCOPE_IDENTITY() AS INT);", expense, cancellationToken: ct)); }
    public async Task<bool> UpdateAsync(Expense expense, CancellationToken ct) { using var c = _factory.CreateConnection(); return await c.ExecuteAsync(new CommandDefinition("UPDATE EXPENSES SET TITLE=@Title,CATEGORY=@Category,QUANTITY=@Quantity,AMOUNT=@Amount,EXPENSE_DATE=@ExpenseDate,NOTE=@Note,UPDATED_DATE=GETDATE() WHERE ID=@Id", expense, cancellationToken: ct)) > 0; }
    public async Task<bool> DeleteAsync(int id, CancellationToken ct) { using var c = _factory.CreateConnection(); return await c.ExecuteAsync(new CommandDefinition("DELETE FROM EXPENSES WHERE ID=@Id", new { Id = id }, cancellationToken: ct)) > 0; }
}
