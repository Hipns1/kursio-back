using Asisya.Plantilla.Domain.Dto.Profiling;
using Asisya.Plantilla.Infraestructure.Interfaces.Profiling;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Application.Features.Profiling.RoleModules.Queries
{
    public class GetModulesByRoleIdsQueryHandler : IRequestHandler<GetModulesByRoleIdsQuery, IReadOnlyList<ModuleDTO>>
    {
        private readonly IRoleModuleQueryRepository _repository;

        public GetModulesByRoleIdsQueryHandler(IRoleModuleQueryRepository repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<ModuleDTO>> Handle(GetModulesByRoleIdsQuery request, CancellationToken cancellationToken)
        {
            if (request.RoleIds == null || !request.RoleIds.Any())
            {
                return new List<ModuleDTO>();
            }

            var modules = await _repository.GetModulesByRoleIdsAsync(request.RoleIds);

            return modules;
        }
    }
}
