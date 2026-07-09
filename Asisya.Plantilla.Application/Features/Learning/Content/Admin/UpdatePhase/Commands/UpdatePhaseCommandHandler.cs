using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Content.Admin.UpdatePhase.Commands
{
    public class UpdatePhaseCommandHandler : IRequestHandler<UpdatePhaseCommand, Unit>
    {
        private readonly IContentRepository _repo;

        public UpdatePhaseCommandHandler(IContentRepository repo)
        {
            _repo = repo;
        }

        public async Task<Unit> Handle(UpdatePhaseCommand request, CancellationToken cancellationToken)
        {
            var phase = await _repo.GetPhaseByIdAsync(request.Id)
                ?? throw new InvalidOperationException($"Fase {request.Id} no encontrada.");

            phase.Name = request.Name;
            phase.Icon = request.Icon;

            await _repo.SaveChangesAsync();

            return Unit.Value;
        }
    }
}
