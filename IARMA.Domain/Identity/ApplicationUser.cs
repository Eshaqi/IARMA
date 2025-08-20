

using IARMA.Domain.Entity;
using Microsoft.AspNetCore.Identity;

namespace IARMA.Domain.Identity;

public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string? ProfileImage { get; set; }

    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }

    public List<RefreshToken> RefreshTokens { get; set; } = new();
}
