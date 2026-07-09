using Asisya.Plantilla.Domain.Dto.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Infraestructure.Interfaces.Profiling
{
    public interface IRoleQueryRepository
    {
        Task<IReadOnlyList<RoleResult>> GetRolesByNamesAsync(IEnumerable<string> roleNames);
    }
}
