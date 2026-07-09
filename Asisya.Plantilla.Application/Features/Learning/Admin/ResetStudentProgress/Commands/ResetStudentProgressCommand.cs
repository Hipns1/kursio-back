using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Admin.ResetStudentProgress.Commands
{
    public class ResetStudentProgressCommand : IRequest<Unit>
    {
        public long StudentId { get; set; }
    }
}
