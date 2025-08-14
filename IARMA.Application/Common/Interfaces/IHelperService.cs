
using IARMA.Domain.Identity;

namespace IARMA.Application.Common.Interfaces;

public interface IHelperService
{
    Task HandleEmailChangeAsync(ApplicationUser user, string newEmail);
    Task<bool> IsEmailUnique(string email);
    Task<bool> IsUniqueUserName(string userName);
    Task<string> GetUserIdAsync(string userName);
    Task<string> GetUserNameAsync(string userId);
}
