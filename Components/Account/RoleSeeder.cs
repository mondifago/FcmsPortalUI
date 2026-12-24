using FcmsPortal.Enums;
using FcmsPortal.Models;
using Microsoft.AspNetCore.Identity;

namespace FcmsPortalUI.Components.Account
{
    public static class RoleSeeder
    {
        public static async Task EnsureRolesAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();

            var roleNames = Enum.GetNames(typeof(UserRole))
                                .Where(n => !string.Equals(n, nameof(UserRole.None), StringComparison.OrdinalIgnoreCase));

            foreach (var roleName in roleNames)
            {
                if (await roleManager.FindByNameAsync(roleName) == null)
                {
                    var result = await roleManager.CreateAsync(new IdentityRole<int>(roleName));
                    if (!result.Succeeded)
                    {
                        throw new Exception($"Failed to create role '{roleName}': {string.Join(", ", result.Errors.Select(e => e.Description))}");
                    }
                }
            }
        } 
    }
}
