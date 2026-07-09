using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Content.Admin.UpdatePhase.Commands
{
    public class UpdatePhaseCommand : IRequest<Unit>
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Icon { get; set; }
    }
}
