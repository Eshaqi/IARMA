

namespace IARMA.Application.Common.Interfaces;

public interface ILoginService
{
    Task<bool> SigningAsync(string username, string password);
}
