using Asisya.Plantilla.Domain.Dto.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Onboarding.Admin.UpdateQuestion.Commands
{
    public class UpdateOnboardingQuestionCommand : IRequest<OnboardingQuestionResult>
    {
        public long Id { get; set; }
        public string Text { get; set; }
        public int Order { get; set; }
        public bool IsActive { get; set; }
        public List<string> Options { get; set; } = new();
    }
}
