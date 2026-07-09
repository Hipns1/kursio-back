using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Content.Admin.DeleteLesson.Commands
{
    public class DeleteLessonCommand : IRequest<Unit>
    {
        public string SlugId { get; set; }
    }
}
