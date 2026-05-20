namespace ProjectTaskManagement.Application.Common;

public static class CacheKeys
{
    public const string ProjectsPrefix = "projects:user:";

    public static string UserProjects(Guid userId, int pageNumber, int pageSize) =>
        $"{ProjectsPrefix}{userId}:p{pageNumber}:s{pageSize}";
}
