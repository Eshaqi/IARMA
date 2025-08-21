
using AutoMapper;
using IARMA.Application.Common.Exceptions;
using IARMA.Application.Common.Interfaces;
using IARMA.Application.DTOs;
using IARMA.Domain.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IARMA.Infrastructure.Services;

public class RolesService : IRolesService
{
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly IMapper _mapper;

    public RolesService(RoleManager<ApplicationRole> roleManager, IMapper mapper)
    {
        _roleManager = roleManager;
        _mapper = mapper;
    }

    public async Task<List<RoleResponseDto>> GetRolesAsync()
    {
        var roles = await _roleManager.Roles.ToListAsync();
        var rolesDto = new List<RoleResponseDto>();
        foreach (var role in roles)
        {
            var roleDto = _mapper.Map<RoleResponseDto>(role);
            rolesDto.Add(roleDto);
        }

        return rolesDto;
    }

    public async Task<RoleResponseDto> GetRoleByIdAsync(string roleId)
    {
        var role = await _roleManager.Roles.FirstOrDefaultAsync(r => r.Id == roleId);
        var roleDto = _mapper.Map<RoleResponseDto>(role);
        return roleDto;
    }

    public async Task<ApplicationRole> CreateRoleAsync(string roleName)
    {
        if(await _roleManager.RoleExistsAsync(roleName))
        {
            throw new BadRequestException($"Role '{roleName}' already exist");
        }

        var role = new ApplicationRole { Name = roleName };
        var result = await _roleManager.CreateAsync(role);

        if(!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new ApplicationException($"Role creation failed: {errors}");
        }
        return role;
    }

    public async Task<ApplicationRole> UpdateRoleAsync(string roleId, string roleName)
    {
        var role = await _roleManager.FindByIdAsync(roleId);
        if(role == null)
        {
            throw new NotFoundException($"Role with Id '{roleId}' not found");
        }

        if(await _roleManager.RoleExistsAsync(roleName) && !string.Equals(role.Name, roleName, StringComparison.OrdinalIgnoreCase))
        {
            throw new BadRequestException($"Role name '{roleName}' already exist");
        }

        role.Name = roleName;

        var result = await _roleManager.UpdateAsync(role);

        if(!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new ApplicationException($"Role creation failed: {errors}");
        }

        return role;
    }

    public async Task<bool> DeleteRoleAsync(string roleId)
    {
        var role = await _roleManager.FindByIdAsync(roleId);
        if(role == null)
        {
            throw new NotFoundException("Role not found");
        }
        if(role.Name == "Admin")
        {
            throw new BadRequestException("You can not delete Admin role");
        }

        var result = await _roleManager.DeleteAsync(role);
        if(!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new ApplicationException($"Role creation failed: {errors}");
        }

        return result.Succeeded;
    }

}
