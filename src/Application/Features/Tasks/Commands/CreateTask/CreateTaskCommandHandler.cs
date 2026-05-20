using AutoMapper;
using MediatR;
using ProjectTaskManagement.Application.Common;
using ProjectTaskManagement.Application.Common.Interfaces;
using ProjectTaskManagement.Application.Common.Models;
using ProjectTaskManagement.Application.Features.Tasks.DTOs;
using ProjectTaskManagement.Domain.Entities;
using ProjectTaskManagement.Domain.Enums;

namespace ProjectTaskManagement.Application.Features.Tasks.Commands.CreateTask;

public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, Result<TaskItemDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly ICacheService _cacheService;
    private readonly IMapper _mapper;

    public CreateTaskCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        ICacheService cacheService,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _cacheService = cacheService;
        _mapper = mapper;
    }

    public async Task<Result<TaskItemDto>> Handle(
        CreateTaskCommand request,
        CancellationToken cancellationToken)
    {
        if (_currentUserService.UserId is not Guid userId)
        {
            return Result<TaskItemDto>.Failure("User is not authenticated.");
        }

        var project = await _unitOfWork.Repository<Project>()
            .FirstOrDefaultAsync(p => p.Id == request.ProjectId && p.UserId == userId, cancellationToken);

        if (project is null)
        {
            return Result<TaskItemDto>.Failure("Project was not found.");
        }

        var task = new TaskItem
        {
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            DueDate = request.DueDate?.ToUniversalTime(),
            Priority = request.Priority,
            Status = TaskItemStatus.Pending,
            ProjectId = request.ProjectId
        };

        await _unitOfWork.Repository<TaskItem>().AddAsync(task, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _cacheService.RemoveByPrefixAsync($"{CacheKeys.ProjectsPrefix}{userId}", cancellationToken);

        return Result<TaskItemDto>.Success(_mapper.Map<TaskItemDto>(task));
    }
}
