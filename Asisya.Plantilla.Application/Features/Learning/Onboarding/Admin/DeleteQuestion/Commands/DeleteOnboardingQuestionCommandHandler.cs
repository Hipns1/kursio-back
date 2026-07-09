using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Onboarding.Admin.DeleteQuestion.Commands
{
    public class DeleteOnboardingQuestionCommandHandler : IRequestHandler<DeleteOnboardingQuestionCommand>
    {
        private readonly IOnboardingRepository _repo;

        public DeleteOnboardingQuestionCommandHandler(IOnboardingRepository repo)
        {
            _repo = repo;
        }

        public async Task Handle(DeleteOnboardingQuestionCommand request, CancellationToken cancellationToken)
        {
            var question = await _repo.GetQuestionByIdAsync(request.Id)
                ?? throw new KeyNotFoundException($"Onboarding question {request.Id} not found");

            await _repo.DeleteQuestionAsync(question);
            await _repo.SaveChangesAsync();
        }
    }
}
