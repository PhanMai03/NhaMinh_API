using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NhaMinh.API.Data;
using NhaMinh.API.DTOs;
using NhaMinh.API.Entities;
using NhaMinh.API.Interfaces;
namespace NhaMinh.API.Services;
public sealed class AuthService(AppDbContext db, IConfiguration configuration) : IAuthService
{
    public async Task<AuthResponseDto> RegisterAsync(RegisterDto r, CancellationToken ct) { var email=r.Email.Trim().ToLowerInvariant(); if(await db.Users.AnyAsync(x=>x.Email==email&&!x.IsDeleted,ct)) throw new AppException("Email này đã được đăng ký tài khoản."); var x=new User{FullName=r.FullName.Trim(),Email=email,PasswordHash=BCrypt.Net.BCrypt.HashPassword(r.Password),PhoneNumber=r.PhoneNumber?.Trim(),Address=r.Address?.Trim(),Role="Customer",IsActive=true,CreatedDate=DateTime.UtcNow};db.Users.Add(x);await db.SaveChangesAsync(ct);return new AuthResponseDto{Token=Token(x),User=Map(x)}; }
    public async Task<AuthResponseDto> LoginAsync(LoginDto r, CancellationToken ct) { var x=await db.Users.FirstOrDefaultAsync(x=>x.Email==r.Email.Trim().ToLowerInvariant()&&!x.IsDeleted,ct);if(x is null||!BCrypt.Net.BCrypt.Verify(r.Password,x.PasswordHash))throw new AppException("Email hoặc mật khẩu không chính xác.",401);if(!x.IsActive)throw new AppException("Tài khoản của bạn đã bị khóa.",403);return new AuthResponseDto{Token=Token(x),User=Map(x)}; }
    public async Task<UserProfileDto> GetProfileAsync(int id,CancellationToken ct)=>Map(await db.Users.AsNoTracking().FirstOrDefaultAsync(x=>x.Id==id&&!x.IsDeleted,ct)??throw new AppException("Không tìm thấy thông tin người dùng.",404));
    private string Token(User x){var key=configuration["Jwt:Key"]??throw new InvalidOperationException("Chưa cấu hình Jwt:Key");var claims=new[]{new Claim(ClaimTypes.NameIdentifier,x.Id.ToString()),new Claim(ClaimTypes.Email,x.Email),new Claim(ClaimTypes.Name,x.FullName),new Claim(ClaimTypes.Role,x.Role)};return new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(configuration["Jwt:Issuer"],configuration["Jwt:Audience"],claims,expires:DateTime.UtcNow.AddDays(7),signingCredentials:new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),SecurityAlgorithms.HmacSha256)));}
    private static UserProfileDto Map(User x)=>new(){Id=x.Id,FullName=x.FullName,Email=x.Email,PhoneNumber=x.PhoneNumber,Address=x.Address,Role=x.Role};
}
