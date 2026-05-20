namespace ProjectTaskManagement.Application.Common.Exceptions;

public class ForbiddenException : Exception
{
    public ForbiddenException(string message = "You are not authorized to access this resource.")
        : base(message)
    {
    }
}
