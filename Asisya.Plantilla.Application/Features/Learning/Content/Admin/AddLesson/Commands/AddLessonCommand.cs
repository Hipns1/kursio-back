using Asisya.Plantilla.Domain.Dto.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Content.Admin.AddLesson.Commands
{
    public class AddLessonCommand : IRequest<LessonContentResult>
    {
        public long CourseId { get; set; }
        public int PhaseOrder { get; set; }
        public string Title { get; set; }
        public string BlocksJson { get; set; }
    }
}
