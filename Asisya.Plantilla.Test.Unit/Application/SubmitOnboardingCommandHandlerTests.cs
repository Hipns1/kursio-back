using System.Text.Json;
using Asisya.Plantilla.Application.Features.Learning.Onboarding.Submit.Commands;
using Asisya.Plantilla.Domain.Dto.Learning;
using Asisya.Plantilla.Domain.Entities.Learning;
using Asisya.Plantilla.Test.Unit.Fakes;

namespace Asisya.Plantilla.Test.Unit.Application
{
    public class SubmitOnboardingCommandHandlerTests
    {
        private static Course Course(long id, string slug) => new()
        {
            Id = id,
            Slug = slug,
            Name = slug,
            Description = "d",
            Icon = "i",
            Color = "#fff",
            Order = (int)id
        };

        private static Course[] SevenCourses() => Enumerable.Range(1, 7)
            .Select(i => Course(i, $"curso-{i}"))
            .ToArray();

        private static OnboardingQuestion Question() => new()
        {
            Id = 1,
            Text = "¿Cuál es tu experiencia?",
            Options = new List<OnboardingOption> { new() { Id = 10, QuestionId = 1, Text = "Junior" } }
        };

        private static SubmitOnboardingCommand Command() => new()
        {
            StudentId = 7,
            Answers = new List<OnboardingAnswerItem> { new() { QuestionId = 1, OptionId = 10 } }
        };

        [Fact]
        public async Task Orders_the_recommended_courses_by_priority()
        {
            var anthropic = new FakeAnthropicService("""
                {"profileSummary":"Junior","estimatedWeeks":10,"recommendedCourses":[
                  {"slug":"curso-3","reason":"c","priority":3},
                  {"slug":"curso-1","reason":"a","priority":1},
                  {"slug":"curso-2","reason":"b","priority":2}]}
                """);
            var handler = new SubmitOnboardingCommandHandler(
                new FakeOnboardingRepository(Question()), new FakeContentRepository(SevenCourses()), anthropic);

            var result = await handler.Handle(Command(), CancellationToken.None);

            Assert.Equal(new[] { "curso-1", "curso-2", "curso-3" }, result.Courses.Select(c => c.Slug));
            Assert.Equal("Junior", result.ProfileSummary);
            Assert.Equal(10, result.EstimatedWeeks);
        }

        [Fact]
        public async Task Defaults_the_estimate_to_twelve_weeks_when_the_model_omits_it()
        {
            var anthropic = new FakeAnthropicService("""
                {"profileSummary":"Junior","recommendedCourses":[{"slug":"curso-1","reason":"a","priority":1}]}
                """);
            var handler = new SubmitOnboardingCommandHandler(
                new FakeOnboardingRepository(Question()), new FakeContentRepository(SevenCourses()), anthropic);

            var result = await handler.Handle(Command(), CancellationToken.None);

            Assert.Equal(12, result.EstimatedWeeks);
        }

        [Fact]
        public async Task Falls_back_to_the_first_six_courses_when_the_model_returns_unusable_json()
        {
            var anthropic = new FakeAnthropicService("No tengo suficiente información.");
            var handler = new SubmitOnboardingCommandHandler(
                new FakeOnboardingRepository(Question()), new FakeContentRepository(SevenCourses()), anthropic);

            var result = await handler.Handle(Command(), CancellationToken.None);

            Assert.Equal(6, result.Courses.Count);
            Assert.Equal(new[] { "curso-1", "curso-2", "curso-3", "curso-4", "curso-5", "curso-6" }, result.Courses.Select(c => c.Slug));
            Assert.Equal(new[] { 1, 2, 3, 4, 5, 6 }, result.Courses.Select(c => c.Priority));
            Assert.Equal(12, result.EstimatedWeeks);
            Assert.Contains("configuración base", result.ProfileSummary);
        }

        [Fact]
        public async Task Falls_back_when_the_model_returns_a_json_object_with_the_wrong_shape()
        {
            var anthropic = new FakeAnthropicService("""{"unexpected":"shape"}""");
            var handler = new SubmitOnboardingCommandHandler(
                new FakeOnboardingRepository(Question()), new FakeContentRepository(SevenCourses()), anthropic);

            var result = await handler.Handle(Command(), CancellationToken.None);

            Assert.Contains("configuración base", result.ProfileSummary);
        }

        [Fact]
        public async Task Falls_back_when_the_anthropic_call_itself_fails()
        {
            var anthropic = new FakeAnthropicService(new HttpRequestException("boom"));
            var handler = new SubmitOnboardingCommandHandler(
                new FakeOnboardingRepository(Question()), new FakeContentRepository(SevenCourses()), anthropic);

            var result = await handler.Handle(Command(), CancellationToken.None);

            Assert.Contains("configuración base", result.ProfileSummary);
            Assert.Equal(6, result.Courses.Count);
        }

        [Fact]
        public async Task Persists_the_fallback_roadmap_when_the_anthropic_call_fails()
        {
            var onboarding = new FakeOnboardingRepository(Question());
            var handler = new SubmitOnboardingCommandHandler(
                onboarding, new FakeContentRepository(SevenCourses()), new FakeAnthropicService(new HttpRequestException("boom")));

            await handler.Handle(Command(), CancellationToken.None);

            var roadmap = Assert.Single(onboarding.RoadmapsUpserted);
            Assert.Equal(7, roadmap.StudentId);
            Assert.Equal(12, roadmap.EstimatedWeeks);
        }

        [Fact]
        public async Task Persists_the_roadmap_against_the_student()
        {
            var anthropic = new FakeAnthropicService("""
                {"profileSummary":"Junior","estimatedWeeks":10,"recommendedCourses":[{"slug":"curso-1","reason":"a","priority":1}]}
                """);
            var onboarding = new FakeOnboardingRepository(Question());
            var handler = new SubmitOnboardingCommandHandler(onboarding, new FakeContentRepository(SevenCourses()), anthropic);

            await handler.Handle(Command(), CancellationToken.None);

            var roadmap = Assert.Single(onboarding.RoadmapsUpserted);
            Assert.Equal(7, roadmap.StudentId);
            Assert.Equal("Junior", roadmap.ProfileSummary);
            Assert.Equal(10, roadmap.EstimatedWeeks);
            Assert.Contains("curso-1", roadmap.RoadmapJson);
            Assert.Equal(1, onboarding.SaveChangesCallCount);
        }

        [Fact]
        public async Task Persists_the_raw_answers_so_the_onboarding_can_be_replayed()
        {
            var anthropic = new FakeAnthropicService("""
                {"profileSummary":"Junior","estimatedWeeks":10,"recommendedCourses":[{"slug":"curso-1","reason":"a","priority":1}]}
                """);
            var onboarding = new FakeOnboardingRepository(Question());
            var handler = new SubmitOnboardingCommandHandler(onboarding, new FakeContentRepository(SevenCourses()), anthropic);

            await handler.Handle(Command(), CancellationToken.None);

            var answers = JsonSerializer.Deserialize<List<OnboardingAnswerItem>>(Assert.Single(onboarding.RoadmapsUpserted).AnswersJson);
            var answer = Assert.Single(answers!);
            Assert.Equal(1, answer.QuestionId);
            Assert.Equal(10, answer.OptionId);
        }

        [Fact]
        public async Task Builds_the_profile_from_the_matching_question_and_option_text()
        {
            var anthropic = new FakeAnthropicService("""
                {"profileSummary":"Junior","estimatedWeeks":10,"recommendedCourses":[{"slug":"curso-1","reason":"a","priority":1}]}
                """);
            var handler = new SubmitOnboardingCommandHandler(
                new FakeOnboardingRepository(Question()), new FakeContentRepository(SevenCourses()), anthropic);

            await handler.Handle(Command(), CancellationToken.None);

            Assert.Contains("¿Cuál es tu experiencia?: Junior", anthropic.LastUserMessage);
        }

        [Fact]
        public async Task Silently_drops_answers_that_reference_an_unknown_question_or_option()
        {
            var anthropic = new FakeAnthropicService("""
                {"profileSummary":"Junior","estimatedWeeks":10,"recommendedCourses":[{"slug":"curso-1","reason":"a","priority":1}]}
                """);
            var handler = new SubmitOnboardingCommandHandler(
                new FakeOnboardingRepository(Question()), new FakeContentRepository(SevenCourses()), anthropic);

            var command = new SubmitOnboardingCommand
            {
                StudentId = 7,
                Answers = new List<OnboardingAnswerItem> { new() { QuestionId = 999, OptionId = 999 } }
            };

            await handler.Handle(command, CancellationToken.None);

            Assert.Contains("Perfil del estudiante:\n\n", anthropic.LastUserMessage);
        }
    }
}
