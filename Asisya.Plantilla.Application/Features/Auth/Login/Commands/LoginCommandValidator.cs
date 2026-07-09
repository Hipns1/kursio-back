using Asisya.Plantilla.Application.Common.Patterns;
using FluentValidation;

namespace Asisya.Plantilla.Application.Features.Auth.Login.Commands
{
    public class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty()
                .WithMessage(ValidationMessages.UsernameRequired)
                .Matches(RegexPatterns.Username)
                .WithMessage(ValidationMessages.UsernameInvalid);

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage(ValidationMessages.PasswordRequired)
                .MinimumLength(8)
                .WithMessage("La contraseña debe tener al menos 8 caracteres");
        }
    }

}
