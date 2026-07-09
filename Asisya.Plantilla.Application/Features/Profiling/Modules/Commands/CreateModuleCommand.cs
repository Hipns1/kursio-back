using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Application.Features.Profiling.Modules.Commands
{
    public class CreateModuleCommand : IRequest<long>
    {
        public string Name { get; set; }
        public string Route { get; set; }
        public string Icon { get; set; }
        public string Component { get; set; }
        public bool IsExcludeNav { get; set; }
        public int Level { get; set; }
    }
}
