using Asisya.Plantilla.Domain.Dto.Learning;
using Asisya.Plantilla.Domain.Entities.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.ExternalService;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;
using System.Text.Json;

namespace Asisya.Plantilla.Application.Features.Learning.Onboarding.Submit.Commands
{
    public class SubmitOnboardingCommandHandler : IRequestHandler<SubmitOnboardingCommand, StudentRoadmapResult>
    {
        private readonly IOnboardingRepository _onboardingRepo;
        private readonly IContentRepository _contentRepo;
        private readonly IAnthropicService _anthropic;

        public SubmitOnboardingCommandHandler(
            IOnboardingRepository onboardingRepo,
            IContentRepository contentRepo,
            IAnthropicService anthropic)
        {
            _onboardingRepo = onboardingRepo;
            _contentRepo = contentRepo;
            _anthropic = anthropic;
        }

        public async Task<StudentRoadmapResult> Handle(SubmitOnboardingCommand request, CancellationToken cancellationToken)
        {
            var questions = await _onboardingRepo.GetActiveQuestionsAsync();
            var courses = await _contentRepo.GetAllCoursesAsync();

            var profileLines = new List<string>();
            foreach (var answer in request.Answers)
            {
                var question = questions.FirstOrDefault(q => q.Id == answer.QuestionId);
                var option = question?.Options.FirstOrDefault(o => o.Id == answer.OptionId);
                if (question != null && option != null)
                    profileLines.Add($"- {question.Text}: {option.Text}");
            }

            var coursesList = string.Join("\n", courses.Select(c =>
                $"  * slug: \"{c.Slug}\" | nombre: \"{c.Name}\" | descripción: \"{c.Description}\""));

            var systemPrompt = @"Eres un asesor educativo experto en tecnología y desarrollo de software.
Tu tarea es analizar el perfil de un estudiante y recomendar un roadmap de aprendizaje personalizado
usando ÚNICAMENTE los cursos disponibles en la plataforma.

Responde EXCLUSIVAMENTE con un objeto JSON válido, sin texto adicional, con esta estructura exacta:
{
  ""profileSummary"": ""Resumen breve del perfil del estudiante en 1-2 oraciones"",
  ""estimatedWeeks"": 12,
  ""recommendedCourses"": [
    {
      ""slug"": ""slug-del-curso"",
      ""reason"": ""Razón específica de por qué este curso va en esta posición del roadmap"",
      ""priority"": 1
    }
  ]
}

Reglas:
- Ordena los cursos de forma lógica (del más básico al más avanzado según el perfil)
- Solo incluye cursos de la lista provista, usando el slug exacto
- Incluye entre 4 y 8 cursos en el roadmap
- El campo priority debe ser un número entero comenzando en 1
- El JSON debe ser válido y parseable";

            var userMessage = $@"Perfil del estudiante:
{string.Join("\n", profileLines)}

Cursos disponibles en la plataforma:
{coursesList}

Genera el roadmap personalizado.";

            StudentRoadmapResult roadmapResult;
            try
            {
                var aiResponse = await _anthropic.RecommendAsync(systemPrompt, userMessage);
                var json = ExtractJson(aiResponse);
                roadmapResult = ParseRoadmapResponse(json);
            }
            catch
            {
                roadmapResult = BuildFallbackRoadmap(courses);
            }

            var answersJson = JsonSerializer.Serialize(request.Answers);
            var roadmapJson = JsonSerializer.Serialize(roadmapResult.Courses);

            var roadmap = new StudentRoadmap
            {
                StudentId = request.StudentId,
                ProfileSummary = roadmapResult.ProfileSummary,
                RoadmapJson = roadmapJson,
                AnswersJson = answersJson,
                EstimatedWeeks = roadmapResult.EstimatedWeeks
            };

            await _onboardingRepo.UpsertStudentRoadmapAsync(roadmap);
            await _onboardingRepo.SaveChangesAsync();

            return roadmapResult;
        }

        private static string ExtractJson(string text)
        {
            var start = text.IndexOf('{');
            var end = text.LastIndexOf('}');
            if (start < 0 || end < 0) throw new InvalidOperationException("No JSON found");
            return text[start..(end + 1)];
        }

        private static StudentRoadmapResult ParseRoadmapResponse(string json)
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var result = new StudentRoadmapResult
            {
                ProfileSummary = root.GetProperty("profileSummary").GetString() ?? "",
                EstimatedWeeks = root.TryGetProperty("estimatedWeeks", out var ew) ? ew.GetInt32() : 12
            };

            if (root.TryGetProperty("recommendedCourses", out var coursesEl))
            {
                foreach (var c in coursesEl.EnumerateArray())
                {
                    result.Courses.Add(new RoadmapCourseItem
                    {
                        Slug = c.GetProperty("slug").GetString() ?? "",
                        Reason = c.TryGetProperty("reason", out var r) ? r.GetString() ?? "" : "",
                        Priority = c.TryGetProperty("priority", out var p) ? p.GetInt32() : 1
                    });
                }
            }

            result.Courses = result.Courses.OrderBy(c => c.Priority).ToList();
            return result;
        }

        private static StudentRoadmapResult BuildFallbackRoadmap(List<Course> courses)
        {
            return new StudentRoadmapResult
            {
                ProfileSummary = "Roadmap generado con configuración base. Podés regenerarlo completando el onboarding nuevamente.",
                EstimatedWeeks = 12,
                Courses = courses.Take(6).Select((c, i) => new RoadmapCourseItem
                {
                    Slug = c.Slug,
                    Reason = "Recomendado como parte del camino de aprendizaje estándar.",
                    Priority = i + 1
                }).ToList()
            };
        }
    }
}
