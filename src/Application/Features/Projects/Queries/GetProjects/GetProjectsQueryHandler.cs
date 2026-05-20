using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ProjectTaskManagement.Application.Common;
using ProjectTaskManagement.Application.Common.Interfaces;
using ProjectTaskManagement.Application.Common.Models;
using ProjectTaskManagement.Application.Features.Projects.DTOs;
using ProjectTaskManagement.Domain.Entities;

namespace ProjectTaskManagement.Application.Features.Projects.Queries.GetProjects;

public class GetProjectsQueryHandler : IRequestHandler<GetProjectsQuery, Result<PaginatedList<ProjectDto>>>
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);

    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly ICacheService _cacheService;
    private readonly IMapper _mapper;

    public GetProjectsQueryHandler(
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

    public async Task<Result<PaginatedList<ProjectDto>>> Handle(
        GetProjectsQuery request,
        CancellationToken cancellationToken)
    {
        if (_currentUserService.UserId is not Guid userId)
        {
            return Result<PaginatedList<ProjectDto>>.Failure("User is not authenticated.");
        }

        var cacheKey = CacheKeys.UserProjects(userId, request.PageNumber, request.PageSize);
        var cached = await _cacheService.GetAsync<PaginatedList<ProjectDto>>(cacheKey, cancellationToken);
        if (cached is not null)
        {
            return Result<PaginatedList<ProjectDto>>.Success(cached);
        }

        var query = _unitOfWork.Repository<Project>()
            .Query()
            .AsNoTracking()
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.CreatedAt);

        var paginatedProjects = await PaginatedList<Project>.CreateAsync(
            query,
            request.PageNumber,
            request.PageSize,
            cancellationToken);

        var projectDtos = _mapper.Map<List<ProjectDto>>(paginatedProjects.Items);
        var response = new PaginatedList<ProjectDto>(
            projectDtos,
            paginatedProjects.TotalCount,
            paginatedProjects.PageNumber,
            paginatedProjects.PageSize);

        await _cacheService.SetAsync(cacheKey, response, CacheDuration, cancellationToken);

        return Result<PaginatedList<ProjectDto>>.Success(response);
    }
}
