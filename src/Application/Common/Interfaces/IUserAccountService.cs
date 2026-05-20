using ProjectTaskManagement.Application.Common.Models;
using ProjectTaskManagement.Domain.Entities;

namespace ProjectTaskManagement.Application.Common.Interfaces;

public interface IUserAccountService
{
    Task<Result<ApplicationUser>> RegisterAsync(
        string fullName,
        string email,
        string password,
        CancellationToken cancellationToken = default);

    Task<Result<ApplicationUser>> AuthenticateAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default);
}
