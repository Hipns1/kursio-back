using Asisya.Plantilla.Domain.Dto.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Admin.Login.Commands
{
    public class AdminLoginCommand : IRequest<AdminLoginResult?>
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
