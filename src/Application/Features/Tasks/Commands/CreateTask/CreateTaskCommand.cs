using MediatR;
using ProjectTaskManagement.Application.Common.Models;
using ProjectTaskManagement.Application.Features.Tasks.DTOs;
using ProjectTaskManagement.Domain.Enums;

namespace ProjectTaskManagement.Application.Features.Tasks.Commands.CreateTask;

public record CreateTaskCommand(
    Guid ProjectId,
    string Title,
    string? Description,
    DateTime? DueDate,
    TaskPriority Priority) : IRequest<Result<TaskItemDto>>;
