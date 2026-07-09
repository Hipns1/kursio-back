using Asisya.Plantilla.Domain.Dto.Profiling;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Application.Features.Profiling.RoleModules.Queries
{
    public class GetModulesByRoleIdsQuery : IRequest<IReadOnlyList<ModuleDTO>>
    {
        public List<long> RoleIds { get; set; }

        public GetModulesByRoleIdsQuery(List<long> roleIds)
        {
            RoleIds = roleIds ?? new List<long>();
        }
    }
}
