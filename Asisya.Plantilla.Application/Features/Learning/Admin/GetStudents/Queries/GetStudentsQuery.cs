using Asisya.Plantilla.Domain.Dto.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Admin.GetStudents.Queries
{
    public class GetStudentsQuery : IRequest<List<StudentSummaryResult>> { }
}
