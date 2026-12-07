using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using NhaMinh.API.DTOs;
using NhaMinh.API.Entities;
using NhaMinh.API.Interfaces;
namespace NhaMinh.API.Services;
public class AuthService : IAuthService
{
    private readonly IUserRepository _users; private readonly IConfiguration _configuration;
    public AuthService(IUserRepository users, IConfiguration configuration) { _users = users; _configuration = configuration; }
    public async Task<AuthResponseDto> RegisterAsync(RegisterDto request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await _users.GetByEmailAsync(email, ct) is not null) throw new AppException("Email này đã được đăng ký tài khoản.");
        var user = new User { FullName = request.FullName.Trim(), Email = email, PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password), PhoneNumber = request.PhoneNumber?.Trim(), Address = request.Address?.Trim(), Role = "Customer", IsActive = true };
        user.Id = await _users.CreateAsync(user, ct); return new AuthResponseDto { Token = GenerateToken(user), User = Map(user) };
    }
    public async Task<AuthResponseDto> LoginAsync(LoginDto request, CancellationToken ct)
    {
        var user = await _users.GetByEmailAsync(request.Email.Trim().ToLowerInvariant(), ct);
        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash)) throw new AppException("Email hoặc mật khẩu không chính xác.", 401);
        if (!user.IsActive) throw new AppException("Tài khoản của bạn đã bị khóa.", 403);
        return new AuthResponseDto { Token = GenerateToken(user), User = Map(user) };
    }
    public async Task<UserProfileDto> GetProfileAsync(int userId, CancellationToken ct)
    { var user = await _users.GetByIdAsync(userId, ct) ?? throw new AppException("Không tìm thấy thông tin người dùng.", 404); return Map(user); }
    private string GenerateToken(User user)
    {
        var key = _configuration["Jwt:Key"] ?? throw new InvalidOperationException("Chưa cấu hình Jwt:Key");
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), new Claim(ClaimTypes.Email, user.Email), new Claim(ClaimTypes.Name, user.FullName), new Claim(ClaimTypes.Role, user.Role) };
        var credentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256);
        return new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(_configuration["Jwt:Issuer"], _configuration["Jwt:Audience"], claims, expires: DateTime.UtcNow.AddDays(7), signingCredentials: credentials));
    }
    private static UserProfileDto Map(User user) { return new UserProfileDto { Id = user.Id, FullName = user.FullName, Email = user.Email, PhoneNumber = user.PhoneNumber, Address = user.Address, Role = user.Role }; }
}
