
namespace IARMA.Application.Common.Interfaces;

public interface IAuthService
{
    Task<bool> SigningAsync(string username, string password);
    Task SignOutAsync();
}
