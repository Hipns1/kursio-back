using System.Text.Json;
using Asisya.Plantilla.Application.Features.Learning.Grade.Commands;
using Asisya.Plantilla.Test.Unit.Fakes;

namespace Asisya.Plantilla.Test.Unit.Application
{
    public class GradeExerciseCommandHandlerTests
    {
        private static GradeExerciseCommand Command(string exerciseType = "multiple-choice", string? code = null) => new()
        {
            ExerciseId = "E1-3",
            ExerciseType = exerciseType,
            Question = "¿Qué es Task<T>?",
            Code = code,
            Explanation = "Es el equivalente de Promise<T>.",
            UserAnswer = "Una promesa"
        };

        [Fact]
        public async Task Parses_a_bare_json_response()
        {
            var anthropic = new FakeAnthropicService("""{"autoCorrect":true,"score":90,"feedback":"Bien"}""");
            var handler = new GradeExerciseCommandHandler(anthropic);

            var result = await handler.Handle(Command(), CancellationToken.None);

            Assert.True(result.AutoCorrect);
            Assert.Equal(90, result.Score);
            Assert.Equal("Bien", result.Feedback);
        }

        [Fact]
        public async Task Parses_a_response_wrapped_in_a_json_code_fence()
        {
            var anthropic = new FakeAnthropicService("```json\n{\"autoCorrect\":false,\"score\":10,\"feedback\":\"Mal\"}\n```");
            var handler = new GradeExerciseCommandHandler(anthropic);

            var result = await handler.Handle(Command(), CancellationToken.None);

            Assert.False(result.AutoCorrect);
            Assert.Equal(10, result.Score);
            Assert.Equal("Mal", result.Feedback);
        }

        [Fact]
        public async Task Parses_a_response_surrounded_by_prose()
        {
            var anthropic = new FakeAnthropicService("""
                Claro, aquí va la evaluación:
                {"autoCorrect":null,"score":50,"feedback":"Parcial"}
                Espero que ayude.
                """);
            var handler = new GradeExerciseCommandHandler(anthropic);

            var result = await handler.Handle(Command(), CancellationToken.None);

            Assert.Null(result.AutoCorrect);
            Assert.Equal(50, result.Score);
            Assert.Equal("Parcial", result.Feedback);
        }

        [Fact]
        public async Task Treats_a_null_autoCorrect_as_a_partially_correct_answer()
        {
            var anthropic = new FakeAnthropicService("""{"autoCorrect":null,"score":60,"feedback":"Casi"}""");
            var handler = new GradeExerciseCommandHandler(anthropic);

            var result = await handler.Handle(Command(), CancellationToken.None);

            Assert.Null(result.AutoCorrect);
        }

        [Fact]
        public async Task Defaults_score_to_zero_and_feedback_to_empty_when_the_model_omits_them()
        {
            var anthropic = new FakeAnthropicService("""{"autoCorrect":true}""");
            var handler = new GradeExerciseCommandHandler(anthropic);

            var result = await handler.Handle(Command(), CancellationToken.None);

            Assert.Equal(0, result.Score);
            Assert.Equal("", result.Feedback);
        }

        [Fact]
        public async Task Reports_an_unevaluated_answer_when_the_model_returns_no_json_at_all()
        {
            var anthropic = new FakeAnthropicService("Lo siento, no puedo evaluar esto.");
            var handler = new GradeExerciseCommandHandler(anthropic);

            var result = await handler.Handle(Command(), CancellationToken.None);

            Assert.Null(result.AutoCorrect);
            Assert.Null(result.Score);
            Assert.Contains("No pudimos evaluar", result.Feedback);
        }

        [Fact]
        public async Task Leaves_the_score_unset_rather_than_zero_when_it_cannot_evaluate()
        {
            var anthropic = new FakeAnthropicService("```\nno es json\n```");
            var handler = new GradeExerciseCommandHandler(anthropic);

            var result = await handler.Handle(Command(), CancellationToken.None);

            Assert.Null(result.Score);
        }

        [Fact]
        public async Task Sends_the_code_along_system_prompt_for_code_along_exercises()
        {
            var anthropic = new FakeAnthropicService("""{"autoCorrect":true,"score":100,"feedback":"ok"}""");
            var handler = new GradeExerciseCommandHandler(anthropic);

            await handler.Handle(Command(exerciseType: "code-along"), CancellationToken.None);

            Assert.Contains("pegó su código", anthropic.LastSystemPrompt);
        }

        [Fact]
        public async Task Sends_the_generic_system_prompt_for_every_other_exercise_type()
        {
            var anthropic = new FakeAnthropicService("""{"autoCorrect":true,"score":100,"feedback":"ok"}""");
            var handler = new GradeExerciseCommandHandler(anthropic);

            await handler.Handle(Command(exerciseType: "find-bug"), CancellationToken.None);

            Assert.Contains("React/TypeScript", anthropic.LastSystemPrompt);
            Assert.DoesNotContain("pegó su código", anthropic.LastSystemPrompt);
        }

        [Fact]
        public async Task Includes_the_exercise_code_in_the_user_message_when_present()
        {
            var anthropic = new FakeAnthropicService("""{"autoCorrect":true,"score":100,"feedback":"ok"}""");
            var handler = new GradeExerciseCommandHandler(anthropic);

            await handler.Handle(Command(code: "var x = 1;"), CancellationToken.None);

            Assert.Contains("Código:", anthropic.LastUserMessage);
            Assert.Contains("var x = 1;", anthropic.LastUserMessage);
        }

        [Fact]
        public async Task Omits_the_code_section_from_the_user_message_when_the_exercise_has_no_code()
        {
            var anthropic = new FakeAnthropicService("""{"autoCorrect":true,"score":100,"feedback":"ok"}""");
            var handler = new GradeExerciseCommandHandler(anthropic);

            await handler.Handle(Command(code: null), CancellationToken.None);

            Assert.DoesNotContain("Código:", anthropic.LastUserMessage);
        }
    }
}
