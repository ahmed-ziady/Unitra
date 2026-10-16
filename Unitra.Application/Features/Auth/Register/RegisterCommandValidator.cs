using FluentValidation;
using Unitra.Application.Common.Security;

namespace Unitra.Application.Features.Auth.Register;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);
        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .Matches(@"[0-9]\d{1,14}$")
            .WithMessage("Invalid phone number format.");   

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8);

        RuleFor(x => x.Role)
            .Must(role => UnitraRoles.All.Contains(role))
            .WithMessage("Invalid role.");
    }
}