using AutoMapper;
using IARMA.Application.Common.Exceptions;
using IARMA.Application.Common.Interfaces;
using IARMA.Application.DTOs;
using IARMA.Domain.Identity;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IARMA.Infrastructure.Services;

public class AdminUserService : IAdminUserService
{
    
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IHelperService _helperService;
    private readonly IMapper _mapper;

    public AdminUserService(UserManager<ApplicationUser> userManager, IMapper mapper, IHelperService helperService)
    {
        _userManager = userManager;
        _mapper = mapper;
        _helperService = helperService;
    }


    public async Task<List<AdminUserDto>> GetAllUsersAsync()
    {
        var users = await _userManager.Users.ToListAsync();

        var usersDto = new List<AdminUserDto>();

        foreach (var user in users)
        {
            var dto = _mapper.Map<AdminUserDto>(user);
            var roles = await _userManager.GetRolesAsync(user);
            dto.Roles = roles;
            usersDto.Add(dto);
        }

        return usersDto;
    }

    public async Task<AdminUserDto> GetUserDetailsByIdAsync(string userId)
    {
        //var user = await _userManager.Users.FirstOrDefaultAsync(x => x.Id == userId);
        var user = await _userManager.FindByIdAsync(await _helperService.GetUserIdAsync(userId));
        if (user == null)
        {
            throw new NotFoundException("User not found");
        }

        var roles = await _userManager.GetRolesAsync(user);
        var userDetailsDto = _mapper.Map<AdminUserDto>(user);
        userDetailsDto.Roles = roles;

        return userDetailsDto;
    }

    public async Task<List<string>> GetUserRolesAsync(string userId)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(x => x.Id == userId);
        if (user == null)
        {
            throw new NotFoundException("User not found");
        }
        var roles = await _userManager.GetRolesAsync(user);
        //return roles.ToList();
        return [.. roles];

    }

    public async Task<bool> AssignUserToRole(string userName, IList<string> roles)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(x =>x.UserName == userName);
        if (user == null)
        {
            throw new NotFoundException("User not found");
        }
        var result = await _userManager.AddToRolesAsync(user, roles);
        return result.Succeeded;
    }

    public async Task<bool> IsInRoleAsync(string userId, string role)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(x => x.Id == userId);
        if (user == null)
        {
            throw new NotFoundException("User not found");
        }
        return await _userManager.IsInRoleAsync(user, role);
    }

    public async Task<bool> UpdateUserRoles(string userName, IList<string> roles)
    {
        var user = await _userManager.FindByNameAsync(userName);
        if (user == null)
        {
            throw new NotFoundException("User not found");
        }
        var existingRoles = await _userManager.GetRolesAsync(user);

        var result = await _userManager.RemoveFromRolesAsync(user,existingRoles);
        result = await _userManager.AddToRolesAsync(user, roles);

        return result.Succeeded;
    }

}
