namespace NhaMinh.API.DTOs;
/// <summary>Thông tin token và người dùng sau xác thực.</summary>
public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public UserProfileDto User { get; set; } = new();
}
