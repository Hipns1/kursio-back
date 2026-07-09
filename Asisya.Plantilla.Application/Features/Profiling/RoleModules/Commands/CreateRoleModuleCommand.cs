using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Application.Features.Profiling.RoleModules.Commands
{
    public class CreateRoleModuleCommand : IRequest<long>
    {
        public long RoleId { get; set; }
        public long ModuleId { get; set; }
    }
}
