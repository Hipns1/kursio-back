using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Content.Admin.DeleteLesson.Commands
{
    public class DeleteLessonCommandHandler : IRequestHandler<DeleteLessonCommand, Unit>
    {
        private readonly IContentRepository _contentRepository;

        public DeleteLessonCommandHandler(IContentRepository contentRepository)
        {
            _contentRepository = contentRepository;
        }

        public async Task<Unit> Handle(DeleteLessonCommand request, CancellationToken cancellationToken)
        {
            var lesson = await _contentRepository.GetLessonBySlugAsync(request.SlugId)
                ?? throw new KeyNotFoundException($"Lesson '{request.SlugId}' not found.");

            if (lesson.IsDefault)
                throw new InvalidOperationException("Default course lessons cannot be deleted.");

            await _contentRepository.DeleteLessonAsync(lesson);
            await _contentRepository.SaveChangesAsync();

            return Unit.Value;
        }
    }
}
