namespace ProjectTaskManagement.Domain.Common;

public static class DomainConstants
{
    public static class Project
    {
        public const int NameMaxLength = 200;
        public const int DescriptionMaxLength = 2000;
    }

    public static class TaskItem
    {
        public const int TitleMaxLength = 200;
        public const int DescriptionMaxLength = 4000;
    }

    public static class User
    {
        public const int FullNameMaxLength = 200;
        public const int EmailMaxLength = 256;
    }
}
