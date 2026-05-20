using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ProjectTaskManagement.Infrastructure.Persistence.Seed;

public static class IdentityRoleSeeder
{
    public const string UserRoleName = "User";

    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("IdentityRoleSeeder");

        if (!await roleManager.RoleExistsAsync(UserRoleName))
        {
            var result = await roleManager.CreateAsync(new IdentityRole<Guid>(UserRoleName));
            if (!result.Succeeded)
            {
                logger.LogWarning(
                    "Failed to seed role {Role}: {Errors}",
                    UserRoleName,
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }
    }
}
