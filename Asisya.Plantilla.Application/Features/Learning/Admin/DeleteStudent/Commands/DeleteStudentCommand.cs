using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Admin.DeleteStudent.Commands
{
    public class DeleteStudentCommand : IRequest<Unit>
    {
        public long Id { get; set; }
    }
}
