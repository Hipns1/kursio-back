using Asisya.Plantilla.Application.Common.Patterns;
using FluentValidation;

namespace Asisya.Plantilla.Application.Features.Profiling.Modules.Commands
{
    public class CreateModuleCommandValidator : AbstractValidator<CreateModuleCommand>
    {
        public CreateModuleCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage(ValidationMessages.NameRequired)
                .MaximumLength(100)
                .WithMessage("El nombre del módulo no debe exceder los 100 caracteres.");

            RuleFor(x => x.Route)
                .NotEmpty()
                .WithMessage("La ruta del módulo es obligatoria.");

            RuleFor(x => x.Level)
                .GreaterThanOrEqualTo(0)
                .WithMessage("El nivel debe ser un valor no negativo.");

            RuleFor(x => x.Icon)
                .MaximumLength(50000)
                .WithMessage("El ícono Base64 excede el tamaño máximo permitido.");
        }
    }
}
