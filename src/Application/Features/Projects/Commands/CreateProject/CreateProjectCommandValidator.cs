using FluentValidation;
using ProjectTaskManagement.Domain.Common;

namespace ProjectTaskManagement.Application.Features.Projects.Commands.CreateProject;

public class CreateProjectCommandValidator : AbstractValidator<CreateProjectCommand>
{
    public CreateProjectCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(DomainConstants.Project.NameMaxLength);

        RuleFor(x => x.Description)
            .MaximumLength(DomainConstants.Project.DescriptionMaxLength)
            .When(x => !string.IsNullOrWhiteSpace(x.Description));
    }
}
