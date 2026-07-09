using Asisya.Plantilla.Domain.Dto.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;
using System.Text.Json;

namespace Asisya.Plantilla.Application.Features.Learning.Content.Admin.UpdateLesson.Commands
{
    public class UpdateLessonCommandHandler : IRequestHandler<UpdateLessonCommand, LessonContentResult>
    {
        private readonly IContentRepository _contentRepository;

        public UpdateLessonCommandHandler(IContentRepository contentRepository)
        {
            _contentRepository = contentRepository;
        }

        public async Task<LessonContentResult> Handle(UpdateLessonCommand request, CancellationToken cancellationToken)
        {
            var lesson = await _contentRepository.GetLessonBySlugAsync(request.SlugId)
                ?? throw new KeyNotFoundException($"Lesson {request.SlugId} not found.");

            var phase = await _contentRepository.GetPhaseByIdAsync(lesson.PhaseId)
                ?? throw new KeyNotFoundException("Phase not found.");

            lesson.Title = request.Title;
            lesson.BlocksJson = request.BlocksJson;

            await _contentRepository.SaveChangesAsync();

            return new LessonContentResult
            {
                Id = lesson.SlugId,
                Phase = phase.Order,
                Title = lesson.Title,
                Blocks = JsonSerializer.Deserialize<JsonElement[]>(lesson.BlocksJson) ?? Array.Empty<JsonElement>()
            };
        }
    }
}
