using Asisya.Plantilla.Domain.Dto.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Content.Admin.UpdateCourse.Commands
{
    public class UpdateCourseCommandHandler : IRequestHandler<UpdateCourseCommand, CourseSummaryResult>
    {
        private readonly IContentRepository _repo;

        public UpdateCourseCommandHandler(IContentRepository repo)
        {
            _repo = repo;
        }

        public async Task<CourseSummaryResult> Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
        {
            var course = await _repo.GetCourseByIdAsync(request.Id)
                ?? throw new InvalidOperationException($"Curso {request.Id} no encontrado.");

            course.Name = request.Name;
            course.Description = request.Description;
            course.Icon = request.Icon;
            course.Color = request.Color;
            course.Slug = request.Slug;
            course.Order = request.Order;
            course.Prerequisites = request.Prerequisites?.Length > 0 ? request.Prerequisites : null;

            await _repo.SaveChangesAsync();

            return new CourseSummaryResult
            {
                Id = course.Id,
                Slug = course.Slug,
                Name = course.Name,
                Description = course.Description,
                Icon = course.Icon,
                Color = course.Color,
                Order = course.Order,
                Prerequisites = course.Prerequisites
            };
        }
    }
}
