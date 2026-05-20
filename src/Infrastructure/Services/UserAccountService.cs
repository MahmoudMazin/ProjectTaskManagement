using Microsoft.AspNetCore.Identity;
using ProjectTaskManagement.Application.Common.Interfaces;
using ProjectTaskManagement.Application.Common.Models;
using ProjectTaskManagement.Domain.Entities;
using ProjectTaskManagement.Infrastructure.Persistence.Seed;

namespace ProjectTaskManagement.Infrastructure.Services;

public class UserAccountService : IUserAccountService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;

    public UserAccountService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<Result<ApplicationUser>> RegisterAsync(
        string fullName,
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        var existingUser = await _userManager.FindByEmailAsync(email);
        if (existingUser is not null)
        {
            return Result<ApplicationUser>.Failure("Email is already registered.");
        }

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            FullName = fullName,
            EmailConfirmed = true
        };

        var createResult = await _userManager.CreateAsync(user, password);
        if (!createResult.Succeeded)
        {
            return Result<ApplicationUser>.Failure(createResult.Errors.Select(e => e.Description));
        }

        if (await _roleManager.RoleExistsAsync(IdentityRoleSeeder.UserRoleName))
        {
            var roleResult = await _userManager.AddToRoleAsync(user, IdentityRoleSeeder.UserRoleName);
            if (!roleResult.Succeeded)
            {
                return Result<ApplicationUser>.Failure(roleResult.Errors.Select(e => e.Description));
            }
        }

        return Result<ApplicationUser>.Success(user);
    }

    public async Task<Result<ApplicationUser>> AuthenticateAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
        {
            return Result<ApplicationUser>.Failure("Invalid email or password.");
        }

        var isValidPassword = await _userManager.CheckPasswordAsync(user, password);
        if (!isValidPassword)
        {
            return Result<ApplicationUser>.Failure("Invalid email or password.");
        }

        return Result<ApplicationUser>.Success(user);
    }
}
