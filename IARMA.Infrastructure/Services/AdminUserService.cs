
using AutoMapper;
using IARMA.Application.Common.Exceptions;
using IARMA.Application.Common.Interfaces;
using IARMA.Application.DTOs;
using IARMA.Domain.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IARMA.Infrastructure.Services;

public class AdminUserService : IAdminUserService
{
    
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IMapper _mapper;

    public AdminUserService(UserManager<ApplicationUser> userManager, IMapper mapper)
    {
        _userManager = userManager;
        _mapper = mapper;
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

}
