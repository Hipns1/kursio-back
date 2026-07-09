using Asisya.Plantilla.Domain.Dto.Auth;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Auth.SesionAudit.Commands
{
    public class RefreshTokenCommand : IRequest<LoginResult>
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
    }
}
