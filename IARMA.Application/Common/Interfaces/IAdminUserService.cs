
using IARMA.Application.DTOs;

namespace IARMA.Application.Common.Interfaces;

public interface IAdminUserService
{
    Task<List<AdminUserDto>> GetAllUsersAsync();
    Task<string> GetUserIdAsync(string userName);
    Task<string> GetUserNameAsync(string userId);
}
