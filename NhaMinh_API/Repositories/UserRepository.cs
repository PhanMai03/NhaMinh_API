using Dapper;
using NhaMinh.API.Data;
using NhaMinh.API.Entities;
using NhaMinh.API.Interfaces;
namespace NhaMinh.API.Repositories;
public class UserRepository : IUserRepository
{
    private readonly DbConnectionFactory _factory;
    public UserRepository(DbConnectionFactory factory) { _factory = factory; }
    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct) { using var c = _factory.CreateConnection(); return await c.QueryFirstOrDefaultAsync<User>(new CommandDefinition("SELECT TOP 1 * FROM TBL_USERS WHERE EMAIL=@Email AND IS_DELETED=0", new { Email = email }, cancellationToken: ct)); }
    public async Task<User?> GetByIdAsync(int id, CancellationToken ct) { using var c = _factory.CreateConnection(); return await c.QueryFirstOrDefaultAsync<User>(new CommandDefinition("SELECT TOP 1 * FROM TBL_USERS WHERE ID=@Id AND IS_DELETED=0", new { Id = id }, cancellationToken: ct)); }
    public async Task<int> CreateAsync(User x, CancellationToken ct) { using var c = _factory.CreateConnection(); return await c.ExecuteScalarAsync<int>(new CommandDefinition("INSERT INTO TBL_USERS(FULL_NAME,EMAIL,PASSWORD_HASH,PHONE_NUMBER,ADDRESS,ROLE,IS_ACTIVE,CREATED_DATE,IS_DELETED) VALUES(@FullName,@Email,@PasswordHash,@PhoneNumber,@Address,@Role,@IsActive,GETDATE(),0); SELECT CAST(SCOPE_IDENTITY() AS INT);", x, cancellationToken: ct)); }
}
