using IARMA.Domain.Identity;
using IARMA.Persistence.Seed;
using Microsoft.AspNetCore.Identity;

namespace IARMA.Api.Extensions;

public static class HostExtensions
{
    public static async Task SeedDataBaseAsync(this IHost app)
    {
        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;

        var roleManager = services.GetRequiredService<RoleManager<ApplicationRole>>();
        await DbSeeder.SeedRolesAsync(roleManager);

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        await DbSeeder.SeedAdminUserAsync(userManager); // optional

    }
}
