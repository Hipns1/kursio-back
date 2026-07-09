using Asisya.Plantilla.Domain.Dto.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Onboarding.GetRoadmap.Queries
{
    public class GetStudentRoadmapQuery : IRequest<StudentRoadmapResult?>
    {
        public long StudentId { get; set; }
    }
}
