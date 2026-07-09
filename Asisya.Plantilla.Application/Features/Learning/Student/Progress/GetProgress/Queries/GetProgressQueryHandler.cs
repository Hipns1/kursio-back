using Asisya.Plantilla.Domain.Dto.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Student.Progress.GetProgress.Queries
{
    public class GetProgressQueryHandler : IRequestHandler<GetProgressQuery, StudentProgressResult?>
    {
        private readonly IStudentProgressRepository _progressRepository;

        public GetProgressQueryHandler(IStudentProgressRepository progressRepository)
        {
            _progressRepository = progressRepository;
        }

        public async Task<StudentProgressResult?> Handle(GetProgressQuery request, CancellationToken cancellationToken)
        {
            var progress = await _progressRepository.GetByStudentIdAsync(request.StudentId);

            if (progress is null)
                return new StudentProgressResult { ProgressData = "{}", LastUpdatedAt = DateTime.UtcNow };

            return new StudentProgressResult
            {
                ProgressData = progress.ProgressData,
                LastUpdatedAt = progress.LastUpdatedAt
            };
        }
    }
}
