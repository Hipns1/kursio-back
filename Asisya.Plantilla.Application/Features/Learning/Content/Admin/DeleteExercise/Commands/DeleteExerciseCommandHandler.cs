using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Content.Admin.DeleteExercise.Commands
{
    public class DeleteExerciseCommandHandler : IRequestHandler<DeleteExerciseCommand, Unit>
    {
        private readonly IContentRepository _contentRepository;

        public DeleteExerciseCommandHandler(IContentRepository contentRepository)
        {
            _contentRepository = contentRepository;
        }

        public async Task<Unit> Handle(DeleteExerciseCommand request, CancellationToken cancellationToken)
        {
            var exercise = await _contentRepository.GetExerciseBySlugAsync(request.SlugId)
                ?? throw new KeyNotFoundException($"Exercise '{request.SlugId}' not found.");

            if (exercise.IsDefault)
                throw new InvalidOperationException("Default course exercises cannot be deleted.");

            await _contentRepository.DeleteExerciseAsync(exercise);
            await _contentRepository.SaveChangesAsync();

            return Unit.Value;
        }
    }
}
