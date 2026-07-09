using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Admin.ResetStudentProgress.Commands
{
    public class ResetStudentProgressCommandHandler : IRequestHandler<ResetStudentProgressCommand, Unit>
    {
        private readonly IStudentProgressRepository _progressRepository;

        public ResetStudentProgressCommandHandler(IStudentProgressRepository progressRepository)
        {
            _progressRepository = progressRepository;
        }

        public async Task<Unit> Handle(ResetStudentProgressCommand request, CancellationToken cancellationToken)
        {
            await _progressRepository.UpsertAsync(request.StudentId, "{}");
            return Unit.Value;
        }
    }
}
