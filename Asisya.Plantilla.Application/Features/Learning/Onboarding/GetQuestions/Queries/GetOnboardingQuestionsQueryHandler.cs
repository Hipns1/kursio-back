using Asisya.Plantilla.Domain.Dto.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Onboarding.GetQuestions.Queries
{
    public class GetOnboardingQuestionsQueryHandler : IRequestHandler<GetOnboardingQuestionsQuery, List<OnboardingQuestionResult>>
    {
        private readonly IOnboardingRepository _repo;

        public GetOnboardingQuestionsQueryHandler(IOnboardingRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<OnboardingQuestionResult>> Handle(GetOnboardingQuestionsQuery request, CancellationToken cancellationToken)
        {
            var questions = await _repo.GetActiveQuestionsAsync();

            return questions.Select(q => new OnboardingQuestionResult
            {
                Id = q.Id,
                Text = q.Text,
                Order = q.Order,
                IsActive = q.IsActive,
                IsDefault = q.IsDefault,
                Options = q.Options.Select(o => new OnboardingOptionResult
                {
                    Id = o.Id,
                    Text = o.Text,
                    Order = o.Order
                }).ToList()
            }).ToList();
        }
    }
}
