using ProjectTaskManagement.Domain.Entities;

namespace ProjectTaskManagement.Application.Common.Interfaces;

public interface IJwtTokenService
{
    JwtTokenResult GenerateToken(ApplicationUser user);
}

public record JwtTokenResult(string AccessToken, DateTime ExpiresAtUtc);
