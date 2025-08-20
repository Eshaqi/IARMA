
namespace IARMA.Application.DTOs;

public class LoginResponseDto
{
    public string UserId { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string AccessToken { get; set; } = default!;
    public string RefreshToken { get; set; } = default!;
    public DateTime RefreshTokenExpires { get; set; }
}
