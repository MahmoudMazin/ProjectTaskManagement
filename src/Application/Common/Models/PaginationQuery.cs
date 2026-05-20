namespace ProjectTaskManagement.Application.Common.Models;

public abstract class PaginationQuery
{
    private const int MaxPageSize = 100;

    public int PageNumber { get; init; } = 1;

    private int _pageSize = 10;

    public int PageSize
    {
        get => _pageSize;
        init => _pageSize = value > MaxPageSize ? MaxPageSize : value < 1 ? 10 : value;
    }
}
