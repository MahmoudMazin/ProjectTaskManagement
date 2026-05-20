using MediatR;
using ProjectTaskManagement.Application.Common.Interfaces;
using ProjectTaskManagement.Application.Common.Models;
using ProjectTaskManagement.Application.Features.Auth.DTOs;

namespace ProjectTaskManagement.Application.Features.Auth.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<AuthResponseDto>>
{
    private readonly IUserAccountService _userAccountService;
    private readonly IJwtTokenService _jwtTokenService;

    public RegisterCommandHandler(
        IUserAccountService userAccountService,
        IJwtTokenService jwtTokenService)
    {
        _userAccountService = userAccountService;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<Result<AuthResponseDto>> Handle(
        RegisterCommand request,
        CancellationToken cancellationToken)
    {
        var registerResult = await _userAccountService.RegisterAsync(
            request.FullName,
            request.Email,
            request.Password,
            cancellationToken);

        if (registerResult.IsFailure)
        {
            return Result<AuthResponseDto>.Failure(registerResult.Errors);
        }

        var token = _jwtTokenService.GenerateToken(registerResult.Value!);

        var response = new AuthResponseDto
        {
            UserId = registerResult.Value!.Id,
            FullName = registerResult.Value.FullName,
            Email = registerResult.Value.Email ?? request.Email,
            AccessToken = token.AccessToken,
            ExpiresAtUtc = token.ExpiresAtUtc
        };

        return Result<AuthResponseDto>.Success(response);
    }
}
