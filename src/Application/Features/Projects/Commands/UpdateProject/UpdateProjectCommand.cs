using MediatR;
using ProjectTaskManagement.Application.Common.Models;
using ProjectTaskManagement.Application.Features.Projects.DTOs;

namespace ProjectTaskManagement.Application.Features.Projects.Commands.UpdateProject;

public record UpdateProjectCommand(
    Guid Id,
    string Name,
    string? Description) : IRequest<Result<ProjectDto>>;
