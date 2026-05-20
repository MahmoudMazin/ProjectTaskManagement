using ProjectTaskManagement.Domain.Enums;
namespace ProjectTaskManagement.Application.Features.Tasks.DTOs;

public class TaskItemDto
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public TaskItemStatus Status { get; set; }

    public DateTime? DueDate { get; set; }

    public TaskPriority Priority { get; set; }

    public Guid ProjectId { get; set; }
}
