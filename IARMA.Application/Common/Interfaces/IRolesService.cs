
using IARMA.Application.DTOs;
using IARMA.Domain.Identity;

namespace IARMA.Application.Common.Interfaces;

public interface IRolesService
{
    Task<ApplicationRole> CreateRoleAsync(string roleName);
    Task<ApplicationRole> UpdateRoleAsync(string roleId, string roleName);
    Task<List<RoleResponseDto>> GetRolesAsync();
    Task<RoleResponseDto> GetRoleByIdAsync(string roleId);
    Task<bool> DeleteRoleAsync(string roleId);
}
