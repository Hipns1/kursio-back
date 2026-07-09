using Asisya.Plantilla.Domain.Dto.Profiling;

namespace Asisya.Plantilla.Infraestructure.Interfaces.Profiling
{
    public interface IRoleModuleQueryRepository
    {
        Task<IReadOnlyList<ModuleDTO>> GetModulesByRoleIdsAsync(List<long> roleIds);
    }
}
