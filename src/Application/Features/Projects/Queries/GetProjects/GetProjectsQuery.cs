using MediatR;
using ProjectTaskManagement.Application.Common.Models;
using ProjectTaskManagement.Application.Features.Projects.DTOs;

namespace ProjectTaskManagement.Application.Features.Projects.Queries.GetProjects;


public class GetProjectsQuery : PaginationQuery, IRequest<Result<PaginatedList<ProjectDto>>>
{
}
