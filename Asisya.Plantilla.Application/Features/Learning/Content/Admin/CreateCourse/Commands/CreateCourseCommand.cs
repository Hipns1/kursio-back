using Asisya.Plantilla.Domain.Dto.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Content.Admin.CreateCourse.Commands
{
    public class CreateCourseCommand : IRequest<CourseSummaryResult>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public string Color { get; set; }
        public string Slug { get; set; }
        public int Order { get; set; }
    }
}
