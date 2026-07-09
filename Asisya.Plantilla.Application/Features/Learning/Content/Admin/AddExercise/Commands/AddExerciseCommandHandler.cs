using Asisya.Plantilla.Domain.Dto.Learning;
using Asisya.Plantilla.Domain.Entities.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;
using System.Text.Json;

namespace Asisya.Plantilla.Application.Features.Learning.Content.Admin.AddExercise.Commands
{
    public class AddExerciseCommandHandler : IRequestHandler<AddExerciseCommand, ExerciseContentResult>
    {
        private readonly IContentRepository _contentRepository;

        public AddExerciseCommandHandler(IContentRepository contentRepository)
        {
            _contentRepository = contentRepository;
        }

        public async Task<ExerciseContentResult> Handle(AddExerciseCommand request, CancellationToken cancellationToken)
        {
            var phase = await _contentRepository.GetPhaseByOrderAsync(request.PhaseOrder, request.CourseId)
                ?? throw new KeyNotFoundException($"Phase with order {request.PhaseOrder} not found in course {request.CourseId}.");

            var maxOrder = await _contentRepository.GetMaxExerciseOrderForPhaseAsync(phase.Id);
            var slugId = $"C{request.PhaseOrder}-{Guid.NewGuid():N}"[..12];

            var exercise = new Exercise
            {
                SlugId = slugId,
                PhaseId = phase.Id,
                ExerciseType = request.ExerciseType,
                Question = request.Question,
                Code = request.Code,
                OptionsJson = request.Options != null ? JsonSerializer.Serialize(request.Options) : null,
                CorrectIndex = request.Correct,
                KeywordsJson = request.Keywords != null ? JsonSerializer.Serialize(request.Keywords) : null,
                BlanksJson = request.Blanks != null ? JsonSerializer.Serialize(request.Blanks) : null,
                Explanation = request.Explanation,
                Order = maxOrder + 1,
                IsDefault = false
            };

            await _contentRepository.AddExerciseAsync(exercise);
            await _contentRepository.SaveChangesAsync();

            return new ExerciseContentResult
            {
                Id = exercise.SlugId,
                Phase = request.PhaseOrder,
                Type = exercise.ExerciseType,
                Question = exercise.Question,
                Code = exercise.Code,
                Options = request.Options,
                Correct = exercise.CorrectIndex,
                Keywords = request.Keywords,
                Blanks = request.Blanks,
                Explanation = exercise.Explanation,
                IsDefault = false
            };
        }
    }
}
