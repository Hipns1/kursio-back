using Asisya.Plantilla.Domain.Dto.Learning;
using Asisya.Plantilla.Domain.Entities.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Onboarding.Admin.UpdateQuestion.Commands
{
    public class UpdateOnboardingQuestionCommandHandler : IRequestHandler<UpdateOnboardingQuestionCommand, OnboardingQuestionResult>
    {
        private readonly IOnboardingRepository _repo;

        public UpdateOnboardingQuestionCommandHandler(IOnboardingRepository repo)
        {
            _repo = repo;
        }

        public async Task<OnboardingQuestionResult> Handle(UpdateOnboardingQuestionCommand request, CancellationToken cancellationToken)
        {
            var question = await _repo.GetQuestionByIdAsync(request.Id)
                ?? throw new KeyNotFoundException($"Onboarding question {request.Id} not found");

            question.Text = request.Text.Trim();
            question.Order = request.Order;
            question.IsActive = request.IsActive;

            question.Options.Clear();
            var newOptions = request.Options
                .Select((text, i) => new OnboardingOption
                {
                    QuestionId = question.Id,
                    Text = text.Trim(),
                    Order = i + 1
                })
                .ToList();
            foreach (var opt in newOptions)
                question.Options.Add(opt);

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
