using Asisya.Plantilla.Domain.Dto.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Student.Progress.GetProgress.Queries
{
    public class GetProgressQuery : IRequest<StudentProgressResult?>
    {
        public long StudentId { get; set; }
    }
}
