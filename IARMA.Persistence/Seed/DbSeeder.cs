
using IARMA.Domain.Identity;
using Microsoft.AspNetCore.Identity;

namespace IARMA.Persistence.Seed;

public class DbSeeder
{
    public static async Task SeedRolesAsync(RoleManager<ApplicationRole> roleManager)
    {
        if (!roleManager.Roles.Any())
        {

            var roles = new[] { "User", "Admin" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(new ApplicationRole { Name = role });
                    if (result.Succeeded)
                    {
                        Console.WriteLine($"✅ Role '{role}' created.");
                    }
                    else
                    {
                        Console.WriteLine($"❌ Failed to create role '{role}': {string.Join(", ", result.Errors.Select(e => e.Description))}");
                    }

                }
            }
        }
    }

    public static async Task SeedAdminUserAsync(UserManager<ApplicationUser> userManager)
    {
        var email = "admin@example.com";
        var password = "Admin@123";

        if (await userManager.FindByEmailAsync(email) == null)
        {
            var adminUser = new ApplicationUser
            {
                FirstName = "Admin",
                LastName = "Admin",
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(adminUser, password);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
                Console.WriteLine($"✅ Admin user created: {email}");
            }
            else
            {
                Console.WriteLine($"❌ Failed to create admin user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }
    }
}
