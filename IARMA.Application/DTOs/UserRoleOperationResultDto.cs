
namespace IARMA.Application.DTOs;

public class UserRoleOperationResultDto
{
    public string UserName { get; set; } = default!;
    public IList<string> Roles { get; set; } = new List<string>();
    public bool Success { get; set; }
}

public class UserRolesDto
{
    public string UserId { get; set; } = default!;
    public List<string> Roles { get; set; } = new();
}

public class UserInRoleDto
{
    public string UserId { get; set; } = default!;
    public string Role { get; set; } = default!;
    public bool IsInRole { get; set; }
}
