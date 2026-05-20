using FluentValidation;
using ProjectTaskManagement.Domain.Common;

namespace ProjectTaskManagement.Application.Features.Auth.Commands.Login;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(DomainConstants.User.EmailMaxLength);

        RuleFor(x => x.Password)
            .NotEmpty();
    }
}
