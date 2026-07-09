using Asisya.Plantilla.Domain.Entities.Profiling;
using Asisya.Plantilla.Infraestructure.Interfaces.Common;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Profiling.RoleModules.Commands
{
    public class CreateRoleModuleCommandHandler : IRequestHandler<CreateRoleModuleCommand, long>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateRoleModuleCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<long> Handle(CreateRoleModuleCommand request, CancellationToken cancellationToken)
        {
            var roleModule = new RoleModule
            {
                RoleId = request.RoleId,
                ModuleId = request.ModuleId
            };

            await _unitOfWork.Repository<RoleModule>().AddAsync(roleModule);
            await _unitOfWork.CompleteAsync();

            return roleModule.Id;
        }
    }
}
