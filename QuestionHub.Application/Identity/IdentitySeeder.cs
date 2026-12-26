using Microsoft.AspNetCore.Identity;

namespace QuestionHub.Infrastructure.Identity;

public static class IdentitySeeder
{
    public static async Task SeedRolesAsync(
        RoleManager<IdentityRole> roleManager)
    {
        string[] roles = { "Admin", "User" };

        foreach (string role in roles)
        {
            bool roleExists = await roleManager.RoleExistsAsync(role);

            if (!roleExists)
            {
                IdentityRole identityRole = new IdentityRole(role);

                await roleManager.CreateAsync(identityRole);
            }
        }
    }
}