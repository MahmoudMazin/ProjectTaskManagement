using FluentValidation;
using ProjectTaskManagement.Domain.Common;
using ProjectTaskManagement.Domain.Enums;

namespace ProjectTaskManagement.Application.Features.Tasks.Commands.CreateTask;

public class CreateTaskCommandValidator : AbstractValidator<CreateTaskCommand>
{
    public CreateTaskCommandValidator()
    {
        RuleFor(x => x.ProjectId)
            .NotEmpty();

        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(DomainConstants.TaskItem.TitleMaxLength);

        RuleFor(x => x.Description)
            .MaximumLength(DomainConstants.TaskItem.DescriptionMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.Description));

        RuleFor(x => x.Priority)
            .IsInEnum();

        RuleFor(x => x.DueDate)
            .Must(dueDate => dueDate is null || dueDate.Value.ToUniversalTime() >= DateTime.UtcNow.Date)
            .WithMessage("Due date cannot be in the past.");
    }
}
