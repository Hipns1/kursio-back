using Asisya.Plantilla.Domain.Dto.Learning;
using Asisya.Plantilla.Domain.Entities.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Content.Admin.CreatePhase.Commands
{
    public class CreatePhaseCommandHandler : IRequestHandler<CreatePhaseCommand, PhaseContentResult>
    {
        private readonly IContentRepository _repo;

        public CreatePhaseCommandHandler(IContentRepository repo)
        {
            _repo = repo;
        }

        public async Task<PhaseContentResult> Handle(CreatePhaseCommand request, CancellationToken cancellationToken)
        {
            var course = await _repo.GetCourseByIdAsync(request.CourseId)
                ?? throw new KeyNotFoundException($"Course {request.CourseId} not found.");

            var maxOrder = await _repo.GetMaxPhaseOrderForCourseAsync(request.CourseId);

            var phase = new Phase
            {
                CourseId = request.CourseId,
                Name = request.Name.Trim(),
                Icon = request.Icon?.Trim() ?? "📖",
                Order = maxOrder + 1,
                IsDefault = false
            };

            await _repo.AddPhaseAsync(phase);
            await _repo.SaveChangesAsync();

            return new PhaseContentResult
            {
                Id = phase.Order,
                DbId = phase.Id,
                Name = phase.Name,
                Icon = phase.Icon,
                Lessons = new(),
                Exercises = new()
            };
        }
    }
}
