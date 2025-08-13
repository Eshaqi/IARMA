
namespace IARMA.Application.DTOs;

public class LoginResponseDto
{
    public string UserId { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string Token { get; set; } = default!;
}
