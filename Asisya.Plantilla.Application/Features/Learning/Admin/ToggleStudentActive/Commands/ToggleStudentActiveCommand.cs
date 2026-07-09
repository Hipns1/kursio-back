using Asisya.Plantilla.Domain.Dto.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Admin.ToggleStudentActive.Commands
{
    public class ToggleStudentActiveCommand : IRequest<StudentSummaryResult>
    {
        public long Id { get; set; }
    }
}
