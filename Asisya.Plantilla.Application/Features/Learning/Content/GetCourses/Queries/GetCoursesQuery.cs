using Asisya.Plantilla.Domain.Dto.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Content.GetCourses.Queries
{
    public class GetCoursesQuery : IRequest<List<CourseSummaryResult>> { }
}
