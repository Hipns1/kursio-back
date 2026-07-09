using Asisya.Plantilla.Application.Common.Patterns;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Application.Features.Audit.SessionAudits.Commands
{
    public class CreateSessionAuditCommandValidator : AbstractValidator<CreateSessionAuditCommand>
    {
        public CreateSessionAuditCommandValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty()
                .WithMessage(ValidationMessages.UsernameRequired)
                .Matches(RegexPatterns.Username)
                .WithMessage(ValidationMessages.UsernameInvalid);

            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage(ValidationMessages.EmailRequired)
                .Matches(RegexPatterns.Email)
                .WithMessage(ValidationMessages.EmailInvalid);

            RuleFor(x => x.IpAddress)
                .NotEmpty()
                .WithMessage("La dirección IP es obligatoria")
                .Matches(RegexPatterns.IpAddress)
                .WithMessage("El formato de la dirección IP no es válido");
        }
    }
}
