using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Application.Features.Auth.Logout.Commands
{
    public class LogoutCommand : IRequest<bool>
    {
        public string RefreshToken { get; set; }
    }
}
