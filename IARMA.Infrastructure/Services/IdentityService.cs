
using AutoMapper;
using IARMA.Application.Common.Interfaces;
using IARMA.Application.DTOs;
using IARMA.Application.Features.Users.Commands;
using IARMA.Domain.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IARMA.Infrastructure.Services;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly IImageService _imageService;
    private readonly IMapper _mapper;

    public IdentityService(IImageService imageService, UserManager<ApplicationUser> userManager, IMapper mapper, RoleManager<ApplicationRole> roleManager)
    {
        _imageService = imageService;
        _userManager = userManager;
        _mapper = mapper;
        _roleManager = roleManager;
    }


    public async Task<UserDto> CreateUserAsync(CreateUserCommand request, CancellationToken cancellationToken = default)
    {
        if (!await IsEmailUnique(request.Email))
        {
            throw new ApplicationException("Email is already in use");
        }

        //Saving profile image
        string? profileImage = null;

        if (request.ProfileImage is not null)
        {

            await using var stream = request.ProfileImage.OpenReadStream();
            var resizeBytes = await _imageService.ResizeImageAsync(stream);
            profileImage = await _imageService.SaveResizedImageAsync(resizeBytes, "profile-images", Path.GetExtension(request.ProfileImage.FileName), cancellationToken);
        }

        // Map command to user entity
        var user = _mapper.Map<ApplicationUser>(request);
        user.ProfileImage = profileImage;
        user.EmailConfirmed = true;

        // Create user
        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new ApplicationException($"User creation failed: {errors}");
        }

        // Assign default role
        if (await _roleManager.RoleExistsAsync("User"))
        {
            await _userManager.AddToRoleAsync(user, "User");

        }
        var roles = await _userManager.GetRolesAsync(user);

        // Map to DTO
        var userDto = _mapper.Map<UserDto>(user);
        userDto.Roles = roles;

        return userDto;
    }

    public async Task<bool> IsEmailUnique(string email)
    {
        var normalizedEmail = _userManager.NormalizeEmail(email);
        var user = await _userManager.Users.FirstOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail);
        return user == null;
    }
}
