using Asisya.Plantilla.Domain.Dto.Learning;
using Asisya.Plantilla.Domain.Entities.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Content.Admin.CreateCourse.Commands
{
    public class CreateCourseCommandHandler : IRequestHandler<CreateCourseCommand, CourseSummaryResult>
    {
        private readonly IContentRepository _repo;

        public CreateCourseCommandHandler(IContentRepository repo)
        {
            _repo = repo;
        }

        public async Task<CourseSummaryResult> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
        {
            if (await _repo.CourseExistsAsync(request.Slug))
                throw new InvalidOperationException($"Ya existe un curso con el slug '{request.Slug}'.");

            var course = new Course
            {
                Name = request.Name.Trim(),
                Description = request.Description?.Trim() ?? string.Empty,
                Icon = request.Icon?.Trim() ?? "📚",
                Color = request.Color?.Trim() ?? "#6366f1",
                Slug = request.Slug.Trim(),
                Order = request.Order,
                IsDefault = false
            };

            await _repo.AddCourseAsync(course);
            await _repo.SaveChangesAsync();

            return new CourseSummaryResult
            {
                Id = course.Id,
                Slug = course.Slug,
                Name = course.Name,
                Description = course.Description,
                Icon = course.Icon,
                Color = course.Color,
                Order = course.Order
            };
        }
    }
}
