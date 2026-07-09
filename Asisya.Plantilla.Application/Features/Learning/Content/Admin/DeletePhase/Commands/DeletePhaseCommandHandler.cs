using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Content.Admin.DeletePhase.Commands
{
    public class DeletePhaseCommandHandler : IRequestHandler<DeletePhaseCommand, Unit>
    {
        private readonly IContentRepository _repo;

        public DeletePhaseCommandHandler(IContentRepository repo)
        {
            _repo = repo;
        }

        public async Task<Unit> Handle(DeletePhaseCommand request, CancellationToken cancellationToken)
        {
            var phase = await _repo.GetPhaseByIdAsync(request.Id)
                ?? throw new KeyNotFoundException($"Phase {request.Id} not found.");

            if (phase.IsDefault)
                throw new InvalidOperationException("Default phases cannot be deleted.");

            await _repo.DeletePhaseAsync(phase);
            await _repo.SaveChangesAsync();

            return Unit.Value;
        }
    }
}
