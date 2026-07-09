using Asisya.Plantilla.Infraestructure.Interfaces.Common;
using MediatR;
using Asisya.Plantilla.Domain.Entities.Profiling;

namespace Asisya.Plantilla.Application.Features.Profiling.Modules.Commands
{
    public class CreateModuleCommandHandler : IRequestHandler<CreateModuleCommand, long>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateModuleCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<long> Handle(CreateModuleCommand request, CancellationToken cancellationToken)
        {
            var module = new Module
            {
                Name = request.Name,
                Path = request.Route,
                Icon = request.Icon,
                Component = request.Component,
                IsExcludeNav = request.IsExcludeNav,
                Level = request.Level
            };

            await _unitOfWork.Repository<Module>().AddAsync(module);
            await _unitOfWork.CompleteAsync();

            return module.Id;
        }
    }
}
