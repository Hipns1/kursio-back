using Asisya.Plantilla.Domain.Dto.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Onboarding.Submit.Commands
{
    public class SubmitOnboardingCommand : IRequest<StudentRoadmapResult>
    {
        public long StudentId { get; set; }
        public List<OnboardingAnswerItem> Answers { get; set; } = new();
    }
}
