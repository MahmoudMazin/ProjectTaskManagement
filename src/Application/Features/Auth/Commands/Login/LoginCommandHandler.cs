using MediatR;
using ProjectTaskManagement.Application.Common.Interfaces;
using ProjectTaskManagement.Application.Common.Models;
using ProjectTaskManagement.Application.Features.Auth.DTOs;

namespace ProjectTaskManagement.Application.Features.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthResponseDto>>
{
    private readonly IUserAccountService _userAccountService;
    private readonly IJwtTokenService _jwtTokenService;

    public LoginCommandHandler(
        IUserAccountService userAccountService,
        IJwtTokenService jwtTokenService)
    {
        _userAccountService = userAccountService;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<Result<AuthResponseDto>> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        var authResult = await _userAccountService.AuthenticateAsync(
            request.Email,
            request.Password,
            cancellationToken);

        if (authResult.IsFailure)
        {
            return Result<AuthResponseDto>.Failure(authResult.Errors);
        }

        var token = _jwtTokenService.GenerateToken(authResult.Value!);

        var response = new AuthResponseDto
        {
            UserId = authResult.Value!.Id,
            FullName = authResult.Value.FullName,
            Email = authResult.Value.Email ?? request.Email,
            AccessToken = token.AccessToken,
            ExpiresAtUtc = token.ExpiresAtUtc
        };

        return Result<AuthResponseDto>.Success(response);
    }
}
