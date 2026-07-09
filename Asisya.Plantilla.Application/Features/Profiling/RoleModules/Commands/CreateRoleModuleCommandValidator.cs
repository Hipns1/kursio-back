using FluentValidation;

namespace Asisya.Plantilla.Application.Features.Profiling.RoleModules.Commands
{
    public class CreateRoleModuleCommandValidator : AbstractValidator<CreateRoleModuleCommand>
    {
        public CreateRoleModuleCommandValidator()
        {
            RuleFor(x => x.RoleId)
                .GreaterThan(0)
                .WithMessage("El ID del rol es obligatorio.");

            RuleFor(x => x.ModuleId)
                .GreaterThan(0)
                .WithMessage("El ID del módulo es obligatorio.");
        }
    }
}
