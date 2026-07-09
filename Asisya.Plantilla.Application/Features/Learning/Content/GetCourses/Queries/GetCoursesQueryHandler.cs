using Asisya.Plantilla.Domain.Dto.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Content.GetCourses.Queries
{
    public class GetCoursesQueryHandler : IRequestHandler<GetCoursesQuery, List<CourseSummaryResult>>
    {
        private readonly IContentRepository _contentRepository;

        public GetCoursesQueryHandler(IContentRepository contentRepository)
        {
            _contentRepository = contentRepository;
        }

        public async Task<List<CourseSummaryResult>> Handle(GetCoursesQuery request, CancellationToken cancellationToken)
        {
            var courses = await _contentRepository.GetAllCoursesAsync();

            return courses.Select(c => new CourseSummaryResult
            {
                Id = c.Id,
                Slug = c.Slug,
                Name = c.Name,
                Description = c.Description,
                Icon = c.Icon,
                Color = c.Color,
                Order = c.Order,
                Prerequisites = c.Prerequisites
            }).ToList();
        }
    }
}
