using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NhaMinh.API.DTOs;
using NhaMinh.API.Interfaces;
namespace NhaMinh.API.Controllers;
/// <summary>Cung cấp đăng ký, đăng nhập và hồ sơ người dùng.</summary>
[ApiController, Route("api/auth"), Authorize]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    public AuthController(IAuthService authService) { _authService = authService; }
    [HttpPost("register"), AllowAnonymous]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto request, CancellationToken ct)
    { return Ok(await _authService.RegisterAsync(request, ct)); }
    [HttpPost("login"), AllowAnonymous]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto request, CancellationToken ct)
    { return Ok(await _authService.LoginAsync(request, ct)); }
    [HttpGet("me")]
    public async Task<ActionResult<UserProfileDto>> Me(CancellationToken ct)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(value, out var userId)) return Unauthorized();
        return Ok(await _authService.GetProfileAsync(userId, ct));
    }
}
