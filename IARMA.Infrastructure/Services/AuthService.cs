using IARMA.Application.Common.Interfaces;
using IARMA.Domain.Identity;
using Microsoft.AspNetCore.Identity;

namespace IARMA.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly SignInManager<ApplicationUser> _signInManager;


    public AuthService(SignInManager<ApplicationUser> signInManager)
    {
        _signInManager = signInManager;
    }


    public async Task<bool> SigningAsync(string username, string password)
    {
        var result = await _signInManager.PasswordSignInAsync(username, password, true, false);
        return result.Succeeded;
    }

    public Task SignOutAsync()
    {
        // If you aren't using Identity cookies, this is effectively a no-op.
        return _signInManager.SignOutAsync();
    }

}
