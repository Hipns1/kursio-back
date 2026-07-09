using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Content.Admin.DeleteCourse.Commands
{
    public class DeleteCourseCommandHandler : IRequestHandler<DeleteCourseCommand, Unit>
    {
        private readonly IContentRepository _repo;

        public DeleteCourseCommandHandler(IContentRepository repo)
        {
            _repo = repo;
        }

        public async Task<Unit> Handle(DeleteCourseCommand request, CancellationToken cancellationToken)
        {
            var course = await _repo.GetCourseByIdAsync(request.Id)
                ?? throw new KeyNotFoundException($"Course {request.Id} not found.");

            if (course.IsDefault)
                throw new InvalidOperationException("Default courses cannot be deleted.");

            await _repo.DeleteCourseAsync(course);
            await _repo.SaveChangesAsync();

            return Unit.Value;
        }
    }
}
