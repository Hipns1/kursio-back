using Asisya.Plantilla.Domain.Entities.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Reflection;
using System.Text.Json;

namespace Asisya.Plantilla.Infraestructure.Seeding
{
    public class OnboardingSeeder : IHostedService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<OnboardingSeeder> _logger;

        public OnboardingSeeder(IServiceScopeFactory scopeFactory, ILogger<OnboardingSeeder> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var repo = scope.ServiceProvider.GetRequiredService<IOnboardingRepository>();

            var existing = await repo.GetAllQuestionsAsync();
            if (existing.Any(q => q.IsDefault))
            {
                _logger.LogInformation("Onboarding questions already seeded — skipping.");
                return;
            }

            var json = ReadEmbeddedJson();
            if (json == null)
            {
                _logger.LogError("DefaultOnboarding.json embedded resource not found.");
                return;
            }

            var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("questions", out var questionsArray))
            {
                _logger.LogError("DefaultOnboarding.json missing 'questions' array.");
                return;
            }

            foreach (var qEl in questionsArray.EnumerateArray())
            {
                var question = new OnboardingQuestion
                {
                    Text = qEl.GetProperty("text").GetString()!,
                    Order = qEl.GetProperty("order").GetInt32(),
                    IsActive = true,
                    IsDefault = true,
                    Options = new List<OnboardingOption>()
                };

                if (qEl.TryGetProperty("options", out var optionsArray))
                {
                    foreach (var oEl in optionsArray.EnumerateArray())
                    {
                        question.Options.Add(new OnboardingOption
                        {
                            Text = oEl.GetProperty("text").GetString()!,
                            Order = oEl.GetProperty("order").GetInt32()
                        });
                    }
                }

                await repo.AddQuestionAsync(question);
                _logger.LogInformation("Seeded onboarding question: '{Text}'", question.Text);
            }

            await repo.SaveChangesAsync();
            _logger.LogInformation("Onboarding questions seeded successfully.");
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

        private string? ReadEmbeddedJson()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var resourceName = assembly.GetManifestResourceNames()
                .FirstOrDefault(n => n.EndsWith("DefaultOnboarding.json"));

            if (resourceName == null) return null;

            using var stream = assembly.GetManifestResourceStream(resourceName);
            if (stream == null) return null;

            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }
    }
}
