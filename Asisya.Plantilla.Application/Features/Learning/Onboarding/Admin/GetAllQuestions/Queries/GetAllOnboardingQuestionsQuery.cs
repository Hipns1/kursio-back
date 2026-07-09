using Asisya.Plantilla.Domain.Dto.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Onboarding.Admin.GetAllQuestions.Queries
{
    public class GetAllOnboardingQuestionsQuery : IRequest<List<OnboardingQuestionResult>>
    {
    }
}
