using Asisya.Plantilla.Domain.Dto.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Onboarding.Admin.CreateQuestion.Commands
{
    public class CreateOnboardingQuestionCommand : IRequest<OnboardingQuestionResult>
    {
        public string Text { get; set; }
        public int Order { get; set; }
        public bool IsActive { get; set; } = true;
        public List<string> Options { get; set; } = new();
    }
}
