using MediatR;
using ProjectTaskManagement.Application.Common.Models;

namespace ProjectTaskManagement.Application.Features.Tasks.Commands.DeleteTask;

public record DeleteTaskCommand(Guid Id) : IRequest<Result>;
