using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Content.Admin.DeleteExercise.Commands
{
    public class DeleteExerciseCommand : IRequest<Unit>
    {
        public string SlugId { get; set; }
    }
}
