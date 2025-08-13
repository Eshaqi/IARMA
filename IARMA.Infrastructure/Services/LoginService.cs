

using IARMA.Application.Common.Interfaces;
using IARMA.Domain.Identity;
using Microsoft.AspNetCore.Identity;

namespace IARMA.Infrastructure.Services;

public class LoginService : ILoginService
{
    private readonly SignInManager<ApplicationUser> _signInManager;

    public LoginService(SignInManager<ApplicationUser> signInManager)
    {
        _signInManager = signInManager;
    }

    public async Task<bool> SigningAsync(string username, string password)
    {
        var result = await _signInManager.PasswordSignInAsync(username, password, true, false);
        return result.Succeeded;
    }
}
