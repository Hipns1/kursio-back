using Asisya.Plantilla.Domain.Dto.Learning;
using Asisya.Plantilla.Domain.Entities.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Onboarding.Admin.CreateQuestion.Commands
{
    public class CreateOnboardingQuestionCommandHandler : IRequestHandler<CreateOnboardingQuestionCommand, OnboardingQuestionResult>
    {
        private readonly IOnboardingRepository _repo;

        public CreateOnboardingQuestionCommandHandler(IOnboardingRepository repo)
        {
            _repo = repo;
        }

        public async Task<OnboardingQuestionResult> Handle(CreateOnboardingQuestionCommand request, CancellationToken cancellationToken)
        {
            var question = new OnboardingQuestion
            {
                Text = request.Text.Trim(),
                Order = request.Order,
                IsActive = request.IsActive,
                IsDefault = false,
                Options = request.Options
                    .Select((text, i) => new OnboardingOption { Text = text.Trim(), Order = i + 1 })
                    .ToList()
            };

            await _repo.AddQuestionAsync(question);
            await _repo.SaveChangesAsync();

            return new OnboardingQuestionResult
            {
                Id = question.Id,
                Text = question.Text,
                Order = question.Order,
                IsActive = question.IsActive,
                IsDefault = question.IsDefault,
                Options = question.Options.Select(o => new OnboardingOptionResult
                {
                    Id = o.Id,
                    Text = o.Text,
                    Order = o.Order
                }).ToList()
            };
        }
    }
}
