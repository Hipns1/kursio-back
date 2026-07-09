using Asisya.Plantilla.Domain.Dto.Learning;
using Asisya.Plantilla.Domain.Entities.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Content.Admin.AddLesson.Commands
{
    public class AddLessonCommandHandler : IRequestHandler<AddLessonCommand, LessonContentResult>
    {
        private readonly IContentRepository _contentRepository;

        public AddLessonCommandHandler(IContentRepository contentRepository)
        {
            _contentRepository = contentRepository;
        }

        public async Task<LessonContentResult> Handle(AddLessonCommand request, CancellationToken cancellationToken)
        {
            var phase = await _contentRepository.GetPhaseByOrderAsync(request.PhaseOrder, request.CourseId)
                ?? throw new KeyNotFoundException($"Phase with order {request.PhaseOrder} not found in course {request.CourseId}.");

            var maxOrder = await _contentRepository.GetMaxLessonOrderForPhaseAsync(phase.Id);
            var slugId = $"L{request.PhaseOrder}-{Guid.NewGuid():N}"[..12];

            var lesson = new Lesson
            {
                SlugId = slugId,
                PhaseId = phase.Id,
                Title = request.Title.Trim(),
                BlocksJson = string.IsNullOrWhiteSpace(request.BlocksJson) ? "[]" : request.BlocksJson,
                Order = maxOrder + 1,
                IsDefault = false
            };

            await _contentRepository.AddLessonAsync(lesson);
            await _contentRepository.SaveChangesAsync();

            return new LessonContentResult
            {
                Id = lesson.SlugId,
                Phase = request.PhaseOrder,
                Title = lesson.Title,
                Blocks = System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement[]>(lesson.BlocksJson)
                         ?? Array.Empty<System.Text.Json.JsonElement>()
            };
        }
    }
}
