using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Application.Features.Profiling.Roles.Commands
{
    public class CreateRoleCommand : IRequest<long>
    {
        public string Name { get; set; }
    }
}
