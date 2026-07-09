using Asisya.Plantilla.Domain.Entities.Profiling;
using Asisya.Plantilla.Infraestructure.Interfaces.Common;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Profiling.Roles.Commands
{
    public class CreateRoleCommandHandler : IRequestHandler<CreateRoleCommand, long>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateRoleCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<long> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
        {
            var role = new Role
            {
                Name = request.Name
            };

            await _unitOfWork.Repository<Role>().AddAsync(role);
            await _unitOfWork.CompleteAsync();

            return role.Id;
        }
    }
}
