using Asisya.Plantilla.Domain.Dto.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;
using System.Text.Json;

namespace Asisya.Plantilla.Application.Features.Learning.Content.Admin.UpdateExercise.Commands
{
    public class UpdateExerciseCommandHandler : IRequestHandler<UpdateExerciseCommand, ExerciseContentResult>
    {
        private readonly IContentRepository _contentRepository;

        public UpdateExerciseCommandHandler(IContentRepository contentRepository)
        {
            _contentRepository = contentRepository;
        }

        public async Task<ExerciseContentResult> Handle(UpdateExerciseCommand request, CancellationToken cancellationToken)
        {
            var exercise = await _contentRepository.GetExerciseBySlugAsync(request.SlugId)
                ?? throw new KeyNotFoundException($"Exercise {request.SlugId} not found.");

            var phase = await _contentRepository.GetPhaseByIdAsync(exercise.PhaseId)
                ?? throw new KeyNotFoundException("Phase not found.");

            exercise.ExerciseType = request.ExerciseType;
            exercise.Question = request.Question;
            exercise.Code = request.Code;
            exercise.OptionsJson = request.Options != null ? JsonSerializer.Serialize(request.Options) : null;
            exercise.CorrectIndex = request.Correct;
            exercise.KeywordsJson = request.Keywords != null ? JsonSerializer.Serialize(request.Keywords) : null;
            exercise.BlanksJson = request.Blanks != null ? JsonSerializer.Serialize(request.Blanks) : null;
            exercise.Explanation = request.Explanation;

            await _contentRepository.SaveChangesAsync();

            return new ExerciseContentResult
            {
                Id = exercise.SlugId,
                Phase = phase.Order,
                Type = exercise.ExerciseType,
                Question = exercise.Question,
                Code = exercise.Code,
                Options = request.Options,
                Correct = exercise.CorrectIndex,
                Keywords = request.Keywords,
                Blanks = request.Blanks,
                Explanation = exercise.Explanation,
                IsDefault = exercise.IsDefault
            };
        }
    }
}
