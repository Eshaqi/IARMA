
namespace IARMA.Application.DTOs;

public record UserTokenDetails(string UserId, string UserName, IList<string> Roles);
