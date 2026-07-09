using Asisya.Plantilla.Domain.Dto.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Onboarding.GetQuestions.Queries
{
    public class GetOnboardingQuestionsQuery : IRequest<List<OnboardingQuestionResult>>
    {
    }
}
