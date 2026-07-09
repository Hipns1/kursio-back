using Asisya.Plantilla.Domain.Dto.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Content.Admin.CreatePhase.Commands
{
    public class CreatePhaseCommand : IRequest<PhaseContentResult>
    {
        public long CourseId { get; set; }
        public string Name { get; set; }
        public string Icon { get; set; }
        public int Order { get; set; }
    }
}
