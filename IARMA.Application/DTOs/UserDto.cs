
namespace IARMA.Application.DTOs;

public class UserDto
{
    public string Id { get; set; } = default!;
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string UserName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    public IList<string> Roles { get; set; } = new List<string>();

    public string? ProfileImage { get; set; }

    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }

    public string FullName => $"{FirstName} {LastName}";
}
