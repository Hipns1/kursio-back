using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Onboarding.Admin.DeleteQuestion.Commands
{
    public class DeleteOnboardingQuestionCommand : IRequest
    {
        public long Id { get; set; }
    }
}
