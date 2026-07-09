using Asisya.Plantilla.Domain.Dto.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;
using System.Text.Json;

namespace Asisya.Plantilla.Application.Features.Learning.Onboarding.GetRoadmap.Queries
{
    public class GetStudentRoadmapQueryHandler : IRequestHandler<GetStudentRoadmapQuery, StudentRoadmapResult?>
    {
        private readonly IOnboardingRepository _repo;

        public GetStudentRoadmapQueryHandler(IOnboardingRepository repo)
        {
            _repo = repo;
        }

        public async Task<StudentRoadmapResult?> Handle(GetStudentRoadmapQuery request, CancellationToken cancellationToken)
        {
            var roadmap = await _repo.GetStudentRoadmapAsync(request.StudentId);
            if (roadmap == null) return null;

            var courses = JsonSerializer.Deserialize<List<RoadmapCourseItem>>(roadmap.RoadmapJson)
                ?? new List<RoadmapCourseItem>();

            return new StudentRoadmapResult
            {
                ProfileSummary = roadmap.ProfileSummary,
                EstimatedWeeks = roadmap.EstimatedWeeks,
                Courses = courses.OrderBy(c => c.Priority).ToList()
            };
        }
    }
}
