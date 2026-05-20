using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ProjectTaskManagement.Domain.Entities;
using ProjectTaskManagement.Domain.Enums;

namespace ProjectTaskManagement.Infrastructure.Persistence.Seed;

public static class DemoDataSeeder
{
    public const string DemoEmail = "demo@example.com";
    public const string DemoPassword = "Password123!";

    public static async Task SeedAsync(IServiceProvider serviceProvider, IHostEnvironment environment)
    {
        if (!environment.IsDevelopment())
        {
            return;
        }

        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DemoDataSeeder");

        if (await context.Projects.AnyAsync())
        {
            return;
        }

        var demoUser = await userManager.FindByEmailAsync(DemoEmail);
        if (demoUser is null)
        {
            demoUser = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                FullName = "Demo User",
                Email = DemoEmail,
                UserName = DemoEmail,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(demoUser, DemoPassword);
            if (!createResult.Succeeded)
            {
                logger.LogWarning(
                    "Demo user was not created: {Errors}",
                    string.Join(", ", createResult.Errors.Select(e => e.Description)));
                return;
            }

            if (await scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>()
                    .RoleExistsAsync(IdentityRoleSeeder.UserRoleName))
            {
                await userManager.AddToRoleAsync(demoUser, IdentityRoleSeeder.UserRoleName);
            }
        }

        var project = new Project
        {
            Name = "Website Redesign",
            Description = "Revamp the company website and backlog.",
            CreatedAt = DateTime.UtcNow,
            UserId = demoUser.Id,
            Tasks = new List<TaskItem>
            {
                new()
                {
                    Title = "Create wireframes",
                    Description = "Prepare low-fidelity wireframes for homepage.",
                    Status = TaskItemStatus.InProgress,
                    Priority = TaskPriority.High,
                    DueDate = DateTime.UtcNow.AddDays(7)
                },
                new()
                {
                    Title = "Implement API integration",
                    Status = TaskItemStatus.Pending,
                    Priority = TaskPriority.Medium,
                    DueDate = DateTime.UtcNow.AddDays(14)
                },
                new()
                {
                    Title = "Write release notes",
                    Status = TaskItemStatus.Completed,
                    Priority = TaskPriority.Low,
                    DueDate = DateTime.UtcNow.AddDays(-1)
                }
            }
        };

        context.Projects.Add(project);
        await context.SaveChangesAsync();

        logger.LogInformation("Demo data seeded for user {Email}", DemoEmail);
    }
}
