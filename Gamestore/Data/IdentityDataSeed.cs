using System.Security.Claims;
using Microsoft.AspNetCore.Identity;

namespace Gamestore.Data;

public static class IdentityDataSeed
{
    public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var rolesWithPermissions = new Dictionary<string, List<string>>
        {
            { "Administrator", new List<string> { "AddGame", "DeleteGame", "ViewGame", "UpdateGame" } },
            { "User", new List<string> { "AddGame", "ViewGame", "UpdateGame" } },
            { "Manager", new List<string> { "ViewGame" } },
            { "Guest", new List<string> { "ViewGame" } },
            { "Moderator", new List<string> { "ViewGame" } },
        };

        foreach (string role in rolesWithPermissions.Keys)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        foreach (string roleName in rolesWithPermissions.Keys)
        {
            var role = await roleManager.FindByNameAsync(roleName);
            foreach (var permission in rolesWithPermissions[roleName])
            {
                await roleManager.AddClaimAsync(role!, new Claim("permission", permission));
            }
        }
    }
}
