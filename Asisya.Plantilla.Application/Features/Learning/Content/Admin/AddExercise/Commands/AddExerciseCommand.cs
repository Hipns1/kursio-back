using Asisya.Plantilla.Domain.Dto.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Content.Admin.AddExercise.Commands
{
    public class AddExerciseCommand : IRequest<ExerciseContentResult>
    {
        public long CourseId { get; set; }
        public int PhaseOrder { get; set; }
        public string ExerciseType { get; set; }
        public string Question { get; set; }
        public string? Code { get; set; }
        public string[]? Options { get; set; }
        public int? Correct { get; set; }
        public string[]? Keywords { get; set; }
        public string[]? Blanks { get; set; }
        public string Explanation { get; set; }
    }
}
