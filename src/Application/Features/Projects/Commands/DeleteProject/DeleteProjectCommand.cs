using MediatR;
using ProjectTaskManagement.Application.Common.Models;

namespace ProjectTaskManagement.Application.Features.Projects.Commands.DeleteProject;

public record DeleteProjectCommand(Guid Id) : IRequest<Result>;
