using Dapper;
using NhaMinh.API.Data;
using NhaMinh.API.Entities;
using NhaMinh.API.Interfaces;
namespace NhaMinh.API.Repositories;
public class ToppingRepository : IToppingRepository
{
    private readonly DbConnectionFactory _factory;
    public ToppingRepository(DbConnectionFactory factory) { _factory = factory; }
    public async Task<IEnumerable<Topping>> GetAllAsync(bool onlyAvailable, CancellationToken ct) { var sql = "SELECT * FROM TBL_TOPPINGS WHERE IS_DELETED=0" + (onlyAvailable ? " AND IS_AVAILABLE=1" : "") + " ORDER BY ID"; using var c = _factory.CreateConnection(); return await c.QueryAsync<Topping>(new CommandDefinition(sql, cancellationToken: ct)); }
    public async Task<Topping?> GetByIdAsync(int id, CancellationToken ct) { using var c = _factory.CreateConnection(); return await c.QueryFirstOrDefaultAsync<Topping>(new CommandDefinition("SELECT TOP 1 * FROM TBL_TOPPINGS WHERE ID=@Id AND IS_DELETED=0", new { Id = id }, cancellationToken: ct)); }
    public async Task<int> CreateAsync(Topping x, CancellationToken ct) { using var c = _factory.CreateConnection(); return await c.ExecuteScalarAsync<int>(new CommandDefinition("INSERT INTO TBL_TOPPINGS(NAME,PRICE,IS_AVAILABLE,CREATED_DATE,IS_DELETED) VALUES(@Name,@Price,@IsAvailable,GETDATE(),0); SELECT CAST(SCOPE_IDENTITY() AS INT);", x, cancellationToken: ct)); }
    public async Task<bool> UpdateAsync(Topping x, CancellationToken ct) { using var c = _factory.CreateConnection(); return await c.ExecuteAsync(new CommandDefinition("UPDATE TBL_TOPPINGS SET NAME=@Name,PRICE=@Price,IS_AVAILABLE=@IsAvailable,UPDATED_DATE=GETDATE() WHERE ID=@Id AND IS_DELETED=0", x, cancellationToken: ct)) > 0; }
    public async Task<bool> SoftDeleteAsync(int id, CancellationToken ct) { using var c = _factory.CreateConnection(); return await c.ExecuteAsync(new CommandDefinition("UPDATE TBL_TOPPINGS SET IS_DELETED=1,UPDATED_DATE=GETDATE() WHERE ID=@Id AND IS_DELETED=0", new { Id = id }, cancellationToken: ct)) > 0; }
}
