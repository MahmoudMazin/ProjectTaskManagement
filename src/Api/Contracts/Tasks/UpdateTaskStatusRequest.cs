using ProjectTaskManagement.Domain.Enums;

namespace ProjectTaskManagement.Api.Contracts.Tasks;

public class UpdateTaskStatusRequest
{
    public TaskItemStatus Status { get; set; }
}
