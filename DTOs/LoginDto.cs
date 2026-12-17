using System.ComponentModel.DataAnnotations;
namespace NhaMinh.API.DTOs;
/// <summary>Dữ liệu đăng nhập.</summary>
public class LoginDto
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required]
    public string Password { get; set; } = string.Empty;
}
