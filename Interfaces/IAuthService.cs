using NhaMinh.API.DTOs;
namespace NhaMinh.API.Interfaces;
public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto request, CancellationToken ct);
    Task<AuthResponseDto> LoginAsync(LoginDto request, CancellationToken ct);
    Task<UserProfileDto> GetProfileAsync(int userId, CancellationToken ct);
}
