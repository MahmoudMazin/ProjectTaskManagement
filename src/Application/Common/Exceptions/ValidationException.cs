namespace ProjectTaskManagement.Application.Common.Exceptions;

public class ValidationException : Exception
{
    public ValidationException(IEnumerable<string> errors)
        : base("One or more validation failures occurred.")
    {
        Errors = errors.ToArray();
    }

    public string[] Errors { get; }
}
