using Dapper;
using NhaMinh.API.Data;
using NhaMinh.API.Entities;
using NhaMinh.API.Interfaces;
namespace NhaMinh.API.Repositories;
public class TableRepository : ITableRepository
{
    private readonly DbConnectionFactory _factory;
    public TableRepository(DbConnectionFactory factory) { _factory = factory; }
    public async Task<IEnumerable<DiningTable>> GetAllAsync(bool onlyActive, CancellationToken ct) { var sql = "SELECT * FROM TBL_TABLES WHERE IS_DELETED=0" + (onlyActive ? " AND IS_ACTIVE=1" : "") + " ORDER BY ID"; using var c = _factory.CreateConnection(); return await c.QueryAsync<DiningTable>(new CommandDefinition(sql, cancellationToken: ct)); }
    public async Task<DiningTable?> GetByIdAsync(int id, CancellationToken ct) { using var c = _factory.CreateConnection(); return await c.QueryFirstOrDefaultAsync<DiningTable>(new CommandDefinition("SELECT TOP 1 * FROM TBL_TABLES WHERE ID=@Id AND IS_DELETED=0", new { Id = id }, cancellationToken: ct)); }
    public async Task<int> CreateAsync(DiningTable x, CancellationToken ct) { using var c = _factory.CreateConnection(); return await c.ExecuteScalarAsync<int>(new CommandDefinition("INSERT INTO TBL_TABLES(TABLE_NAME,STATUS,IS_ACTIVE,CREATED_DATE,IS_DELETED) VALUES(@TableName,@Status,@IsActive,GETDATE(),0); SELECT CAST(SCOPE_IDENTITY() AS INT);", x, cancellationToken: ct)); }
    public async Task<bool> UpdateAsync(DiningTable x, CancellationToken ct) { using var c = _factory.CreateConnection(); return await c.ExecuteAsync(new CommandDefinition("UPDATE TBL_TABLES SET TABLE_NAME=@TableName,STATUS=@Status,IS_ACTIVE=@IsActive,UPDATED_DATE=GETDATE() WHERE ID=@Id AND IS_DELETED=0", x, cancellationToken: ct)) > 0; }
    public async Task<bool> UpdateStatusAsync(int id, string status, CancellationToken ct) { using var c = _factory.CreateConnection(); return await c.ExecuteAsync(new CommandDefinition("UPDATE TBL_TABLES SET STATUS=@Status,UPDATED_DATE=GETDATE() WHERE ID=@Id AND IS_DELETED=0", new { Id = id, Status = status }, cancellationToken: ct)) > 0; }
    public async Task<bool> SoftDeleteAsync(int id, CancellationToken ct) { using var c = _factory.CreateConnection(); return await c.ExecuteAsync(new CommandDefinition("UPDATE TBL_TABLES SET IS_DELETED=1,UPDATED_DATE=GETDATE() WHERE ID=@Id AND IS_DELETED=0", new { Id = id }, cancellationToken: ct)) > 0; }
}
