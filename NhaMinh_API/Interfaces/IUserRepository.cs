using NhaMinh.API.Entities;
namespace NhaMinh.API.Interfaces;
public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct);
    Task<User?> GetByIdAsync(int id, CancellationToken ct);
    Task<int> CreateAsync(User user, CancellationToken ct);
}
