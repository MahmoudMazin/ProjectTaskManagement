using Microsoft.AspNetCore.Identity;

namespace ProjectTaskManagement.Domain.Entities;

/// <summary>
/// Application user integrated with ASP.NET Core Identity.
/// Id, Email, and PasswordHash are provided by <see cref="IdentityUser{Guid}"/>.
/// </summary>
public class ApplicationUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = string.Empty;

    public ICollection<Project> Projects { get; set; } = new List<Project>();
}
