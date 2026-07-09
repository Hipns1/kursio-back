using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Content.Admin.DeletePhase.Commands
{
    public class DeletePhaseCommand : IRequest<Unit>
    {
        public long Id { get; set; }
    }
}
