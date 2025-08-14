

namespace IARMA.Application.DTOs;

public class AdminUserDto : UserDto
{
    public IList<string> Roles { get; set; } = new List<string>();
}
