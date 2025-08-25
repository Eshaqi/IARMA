
using IARMA.Application.DTOs;

namespace IARMA.Application.Common.Interfaces;

public interface IAdminUserService
{
    Task<List<AdminUserDto>> GetAllUsersAsync();
    Task<AdminUserDto> GetUserDetailsByIdAsync(string userId);

    //User's Role
    Task<List<string>> GetUserRolesAsync(string userId);
    Task<bool> IsInRoleAsync(string userId, string role);

    Task<bool> AssignUserToRole(string userName, IList<string> roles);
    Task<bool> UpdateUserRoles(string userName, IList<string> roles);
}
