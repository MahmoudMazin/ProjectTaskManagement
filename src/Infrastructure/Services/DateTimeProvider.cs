using ProjectTaskManagement.Application.Common.Interfaces;

namespace ProjectTaskManagement.Infrastructure.Services;

public class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
