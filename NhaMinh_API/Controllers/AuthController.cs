using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NhaMinh_API.DTOs.Auth;
using NhaMinh_API.Services;
using System.Security.Claims;

namespace NhaMinh_API.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // POST: api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            try
            {
                var result = await _authService.RegisterAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {
                var result = await _authService.LoginAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        // GET: api/auth/me (Yêu cầu đăng nhập - có Token hợp lệ)
        [Authorize]
        [HttpGet("me")]
        public IActionResult GetProfile()
        {
            return Ok(new
            {
                Id = User.FindFirstValue(ClaimTypes.NameIdentifier),
                FullName = User.FindFirstValue(ClaimTypes.Name),
                Email = User.FindFirstValue(ClaimTypes.Email),
                Role = User.FindFirstValue(ClaimTypes.Role)
            });
        }

        // GET: api/auth/check-admin (Chỉ tài khoản có Role = "Admin" mới gọi được)
        [Authorize(Roles = "Admin")]
        [HttpGet("check-admin")]
        public IActionResult CheckAdmin()
        {
            return Ok(new { message = "Xác thực quyền Admin thành công!" });
        }
    }
}