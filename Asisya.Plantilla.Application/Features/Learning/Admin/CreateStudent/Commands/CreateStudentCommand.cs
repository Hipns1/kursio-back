using Asisya.Plantilla.Domain.Dto.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Admin.CreateStudent.Commands
{
    public class CreateStudentCommand : IRequest<CreateStudentResult>
    {
        public string Name { get; set; }
        public string DocumentNumber { get; set; }
        public List<long> AllowedCourseIds { get; set; } = new();
    }
}
