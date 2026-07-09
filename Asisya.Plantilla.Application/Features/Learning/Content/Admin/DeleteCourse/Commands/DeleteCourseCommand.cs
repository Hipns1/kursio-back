using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Content.Admin.DeleteCourse.Commands
{
    public class DeleteCourseCommand : IRequest<Unit>
    {
        public long Id { get; set; }
    }
}
