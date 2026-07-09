using Asisya.Plantilla.Domain.Dto.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Grade.Commands
{
    public class GradeExerciseCommand : IRequest<GradeExerciseResult>
    {
        public string ExerciseId { get; set; }
        public string ExerciseType { get; set; }
        public string Question { get; set; }
        public string? Code { get; set; }
        public string Explanation { get; set; }
        public string UserAnswer { get; set; }
    }
}
