using Asisya.Plantilla.Domain.Dto.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Content.Admin.UpdateLesson.Commands
{
    public class UpdateLessonCommand : IRequest<LessonContentResult>
    {
        public string? SlugId { get; set; }
        public string Title { get; set; }
        public string BlocksJson { get; set; }
    }
}
