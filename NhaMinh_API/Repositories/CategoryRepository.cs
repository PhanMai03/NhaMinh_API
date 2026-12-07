using Dapper;
using NhaMinh.API.Data;
using NhaMinh.API.Entities;
using NhaMinh.API.Interfaces;
namespace NhaMinh.API.Repositories;
public class CategoryRepository : ICategoryRepository
{
    private readonly DbConnectionFactory _factory;
    public CategoryRepository(DbConnectionFactory factory) { _factory = factory; }
    public async Task<IEnumerable<Category>> GetAllAsync(bool onlyActive, CancellationToken ct) { var sql = "SELECT * FROM TBL_CATEGORIES WHERE IS_DELETED=0" + (onlyActive ? " AND IS_ACTIVE=1" : "") + " ORDER BY ID"; using var c = _factory.CreateConnection(); return await c.QueryAsync<Category>(new CommandDefinition(sql, cancellationToken: ct)); }
    public async Task<Category?> GetByIdAsync(int id, CancellationToken ct) { using var c = _factory.CreateConnection(); return await c.QueryFirstOrDefaultAsync<Category>(new CommandDefinition("SELECT TOP 1 * FROM TBL_CATEGORIES WHERE ID=@Id AND IS_DELETED=0", new { Id = id }, cancellationToken: ct)); }
    public async Task<int> CreateAsync(Category x, CancellationToken ct) { using var c = _factory.CreateConnection(); return await c.ExecuteScalarAsync<int>(new CommandDefinition("INSERT INTO TBL_CATEGORIES(NAME,DESCRIPTION,IS_ACTIVE,CREATED_DATE,IS_DELETED) VALUES(@Name,@Description,@IsActive,GETDATE(),0); SELECT CAST(SCOPE_IDENTITY() AS INT);", x, cancellationToken: ct)); }
    public async Task<bool> UpdateAsync(Category x, CancellationToken ct) { using var c = _factory.CreateConnection(); return await c.ExecuteAsync(new CommandDefinition("UPDATE TBL_CATEGORIES SET NAME=@Name,DESCRIPTION=@Description,IS_ACTIVE=@IsActive,UPDATED_DATE=GETDATE() WHERE ID=@Id AND IS_DELETED=0", x, cancellationToken: ct)) > 0; }
    public async Task<bool> SoftDeleteAsync(int id, CancellationToken ct) { using var c = _factory.CreateConnection(); return await c.ExecuteAsync(new CommandDefinition("UPDATE TBL_CATEGORIES SET IS_DELETED=1,UPDATED_DATE=GETDATE() WHERE ID=@Id AND IS_DELETED=0", new { Id = id }, cancellationToken: ct)) > 0; }
}
