using Asisya.Plantilla.Application.Common.Patterns;
using FluentValidation;

namespace Asisya.Plantilla.Application.Features.Profiling.Roles.Commands
{
    public class CreateRoleCommandValidator : AbstractValidator<CreateRoleCommand>
    {
        public CreateRoleCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage(ValidationMessages.NameRequired)
                .MaximumLength(50)
                .WithMessage("El nombre del rol no debe exceder los 50 caracteres.");
        }
    }
}
