using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ProjectTaskManagement.Application.Common.Interfaces;
using ProjectTaskManagement.Application.Common.Models;
using ProjectTaskManagement.Application.Features.Tasks.DTOs;
using ProjectTaskManagement.Domain.Entities;

namespace ProjectTaskManagement.Application.Features.Tasks.Queries.GetTasksByProject;

public class GetTasksByProjectQueryHandler : IRequestHandler<GetTasksByProjectQuery, Result<IReadOnlyList<TaskItemDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;

    public GetTasksByProjectQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _mapper = mapper;
    }

    public async Task<Result<IReadOnlyList<TaskItemDto>>> Handle(
        GetTasksByProjectQuery request,
        CancellationToken cancellationToken)
    {
        if (_currentUserService.UserId is not Guid userId)
        {
            return Result<IReadOnlyList<TaskItemDto>>.Failure("User is not authenticated.");
        }

        var projectExists = await _unitOfWork.Repository<Project>()
            .FirstOrDefaultAsync(p => p.Id == request.ProjectId && p.UserId == userId, cancellationToken);

        if (projectExists is null)
        {
            return Result<IReadOnlyList<TaskItemDto>>.Failure("Project was not found.");
        }

        var tasks = await _unitOfWork.Repository<TaskItem>()
            .Query()
            .AsNoTracking()
            .Where(t => t.ProjectId == request.ProjectId)
            .OrderBy(t => t.Status)
            .ThenByDescending(t => t.Priority)
            .ThenBy(t => t.DueDate)
            .ToListAsync(cancellationToken);

        var taskDtos = _mapper.Map<IReadOnlyList<TaskItemDto>>(tasks);
        return Result<IReadOnlyList<TaskItemDto>>.Success(taskDtos);
    }
}
