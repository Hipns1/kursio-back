using Asisya.Plantilla.Domain.Dto.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Admin.UpdateStudent.Commands
{
    public class UpdateStudentCommand : IRequest<StudentSummaryResult>
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string DocumentNumber { get; set; }
        public List<long> AllowedCourseIds { get; set; } = new();
        public bool IsActive { get; set; }
    }
}
