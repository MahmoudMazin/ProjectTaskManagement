using MediatR;
using ProjectTaskManagement.Application.Common.Models;
using ProjectTaskManagement.Application.Features.Auth.DTOs;

namespace ProjectTaskManagement.Application.Features.Auth.Commands.Register;

public record RegisterCommand(
    string FullName,
    string Email,
    string Password) : IRequest<Result<AuthResponseDto>>;
