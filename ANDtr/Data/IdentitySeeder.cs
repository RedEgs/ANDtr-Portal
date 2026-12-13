using ANDtr.Models;
using Microsoft.AspNetCore.Identity;

namespace ANDtr.Data;

public static class IdentitySeeder
{
    // Makes sure both roles exist and that there is at least one employee account.
    // Safe to run on every startup - it only creates what's missing.
    public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<AppUser>>();

        foreach (var role in new[] { Roles.Employee, Roles.Customer })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // The first employee's details come from appsettings.Development.json, not the code
        var email = config["SeedEmployee:Email"];
        var password = config["SeedEmployee:Password"];
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            return;
        }

        if (await userManager.FindByNameAsync(email) == null)
        {
            var employee = new AppUser { UserName = email, Email = email, DisplayName = "Employee" };
            var result = await userManager.CreateAsync(employee, password);   // hashes the password for you
            if (!result.Succeeded)
            {
                throw new Exception("Couldn't create the seed employee: " +
                                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
            await userManager.AddToRoleAsync(employee, Roles.Employee);
        }
    }
}
