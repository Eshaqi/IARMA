
using IARMA.Application.Common.Exceptions;
using IARMA.Application.Common.Interfaces;
using IARMA.Domain.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IARMA.Infrastructure.Services;

public class HelperService : IHelperService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public HelperService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<bool> IsEmailUnique(string email)
    {
        var normalizedEmail = _userManager.NormalizeEmail(email);
        var user = await _userManager.Users.FirstOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail);
        return user == null;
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

    public async Task<string> GetUserIdAsync(string userName)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(x => x.UserName == userName);
        if (user == null)
        {
            throw new NotFoundException("User not found");
        }
        return user.Id;
    }

    public async Task<string> GetUserNameAsync(string userId)
    {

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            throw new NotFoundException($"User with ID '{userId}' not found.");
        }
        return user.UserName!;
    }
}
