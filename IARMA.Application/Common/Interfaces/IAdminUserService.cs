
using IARMA.Application.DTOs;

namespace IARMA.Application.Common.Interfaces;

public interface IAdminUserService
{
    Task<List<AdminUserDto>> GetAllUsersAsync();
    Task<AdminUserDto> GetUserDetailsByIdAsync(string userId);
}
