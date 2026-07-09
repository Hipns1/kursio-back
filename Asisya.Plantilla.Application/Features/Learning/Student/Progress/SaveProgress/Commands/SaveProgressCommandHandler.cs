using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Student.Progress.SaveProgress.Commands
{
    public class SaveProgressCommandHandler : IRequestHandler<SaveProgressCommand, bool>
    {
        private readonly IStudentProgressRepository _progressRepository;

        public SaveProgressCommandHandler(IStudentProgressRepository progressRepository)
        {
            _progressRepository = progressRepository;
        }

        public async Task<bool> Handle(SaveProgressCommand request, CancellationToken cancellationToken)
        {
            await _progressRepository.UpsertAsync(request.StudentId, request.ProgressData);
            return true;
        }
    }
}
