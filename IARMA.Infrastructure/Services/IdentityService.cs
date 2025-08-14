
using AutoMapper;
using IARMA.Application.Common.Exceptions;
using IARMA.Application.Common.Interfaces;
using IARMA.Application.DTOs;
using IARMA.Application.Features.Users.Commands.Create;
using IARMA.Application.Features.Users.Commands.Update;
using IARMA.Domain.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace IARMA.Infrastructure.Services;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly IImageService _imageService;
    private readonly IMapper _mapper;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public IdentityService(IImageService imageService, UserManager<ApplicationUser> userManager, IMapper mapper, RoleManager<ApplicationRole> roleManager, IHttpContextAccessor httpContextAccessor)
    {
        _imageService = imageService;
        _userManager = userManager;
        _mapper = mapper;
        _roleManager = roleManager;
        _httpContextAccessor = httpContextAccessor;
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
        user.UserName = request.Email;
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

        // Map to DTO
        var userDto = _mapper.Map<UserDto>(user);
 

        return userDto;
    }

    public async Task<UserDto> UpdateUserAsync(UpdateUserCommand request, CancellationToken cancellationToken = default)
    {
        //Get current user ID
        var currentUserId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if(string.IsNullOrEmpty(currentUserId))
        {
            throw new UnauthorizedAccessException("User is not authenticated");
        }

        //Load the user
        var updateUser = await _userManager.FindByIdAsync(currentUserId);
        if(updateUser == null)
        {
            throw new NotFoundException("User not found");
        }

        // Handle email + username change
        if(!string.IsNullOrWhiteSpace(request.Email) && !string.Equals(request.Email, updateUser.Email, StringComparison.OrdinalIgnoreCase))
        {
            await HandleEmailChangeAsync(updateUser, request.Email);
            updateUser.UserName = request.Email;
        }

        // store old image path before mapping
        var oldImagePath = updateUser.ProfileImage;

        _mapper.Map(request, updateUser, opts =>
        {
            opts.Items["IgnoreProfileImage"] = true;
        });

        // Handle profile image update
        if(request.ProfileImage != null && request.ProfileImage.Length > 0)
        {
           

            await using var stream = request.ProfileImage.OpenReadStream();
            var resizedBytes = await _imageService.ResizeImageAsync(stream);
            var newImagePath = await _imageService.SaveResizedImageAsync(
                resizedBytes,
                "profile-images",
                Path.GetExtension(request.ProfileImage.FileName),
                cancellationToken
            );
            
            // delete old image if new one is successfully saved
            updateUser.ProfileImage = newImagePath;

            if(!string.IsNullOrEmpty(oldImagePath))
            {
                await _imageService.DeleteImageAsync(oldImagePath);
            }
        }

        //Persist changes
        var result = await _userManager.UpdateAsync(updateUser);
        if(!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new ApplicationException($"Update failed {errors}");
        }

        var updateUserDto = _mapper.Map<UserDto>(updateUser);
     
        return updateUserDto;
    }

    public async Task<UserDto> GetUserDetailsAsync()
    {
        //Get current user ID
        var currentUserId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(currentUserId))
        {
            throw new UnauthorizedAccessException("User is not authenticated");
        }

        //Load the user
        var user = await _userManager.FindByIdAsync(currentUserId);
        if (user == null)
        {
            throw new NotFoundException("User not found");
        }

        var userDetailsDto = _mapper.Map<UserDto>(user);
    
        return userDetailsDto;
    }

    public async Task<bool> DeleteUserAsync()
    {
        //Get current user ID
        var currentUserId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(currentUserId))
        {
            throw new UnauthorizedAccessException("User is not authenticated");
        }

        //Load the user
        var deleteUser = await _userManager.FindByIdAsync(currentUserId);
        if (deleteUser == null)
        {
            throw new NotFoundException("User not found");
        }

        if (deleteUser.Email == "system@example.com" || deleteUser.Email == "admin@example.com")
        {
            throw new ForbiddenOperationException("You can not delete system or admin user");
        }
        if (deleteUser.ProfileImage != null)
        {
            await _imageService.DeleteImageAsync(deleteUser.ProfileImage);
        }

        var result = await _userManager.DeleteAsync(deleteUser);
        return result.Succeeded;
    }

    public async Task<bool> IsEmailUnique(string email)
    {
        var normalizedEmail = _userManager.NormalizeEmail(email);
        var user = await _userManager.Users.FirstOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail);
        return user == null;
    }

    public async Task<string> GetUserIdAsync(string userName)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(x=> x.UserName == userName);
        if (user == null)
        {
            throw new NotFoundException("User not found");
        }
        return await _userManager.GetUserIdAsync(user);
    }

    public async Task<bool> IsUniqueUserName(string userName)
    {
        var normalizedUserName = userName.Trim().ToLower();
        var user = await _userManager.Users.FirstOrDefaultAsync(u => u.NormalizedUserName == normalizedUserName.ToUpper());
        return user == null;
    }

    public async Task HandleEmailChangeAsync(ApplicationUser user, string newEmail)
    {
        if (string.Equals(user.Email, newEmail, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (!await IsEmailUnique(newEmail))
        {
            throw new ApplicationException("Email is already in use");
        }

        var token = await _userManager.GenerateChangeEmailTokenAsync(user, newEmail);
        var result = await _userManager.ChangeEmailAsync(user, newEmail, token);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(_e => _e.Description));
            throw new ApplicationException($"Email update failed: {errors}");
        }

        user.UserName = newEmail;
        var usernameResult = await _userManager.UpdateAsync(user);

        if (!usernameResult.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(_e => _e.Description));
            throw new ApplicationException($"Username update failed: {errors}");
        }

    }

}
