using Asisya.Plantilla.Domain.Dto.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.ExternalService;
using MediatR;
using System.Text.Json;

namespace Asisya.Plantilla.Application.Features.Learning.Grade.Commands
{
    public class GradeExerciseCommandHandler : IRequestHandler<GradeExerciseCommand, GradeExerciseResult>
    {
        private readonly IAnthropicService _anthropic;

        public GradeExerciseCommandHandler(IAnthropicService anthropic)
        {
            _anthropic = anthropic;
        }

        public async Task<GradeExerciseResult> Handle(GradeExerciseCommand request, CancellationToken cancellationToken)
        {
            var isCodeAlong = request.ExerciseType == "code-along";

            var system = isCodeAlong
                ? """
                  Sos un evaluador de ejercicios de .NET backend. El alumno completó un code-along y pegó su código.
                  Evaluá si el código es correcto, funcional y sigue el patrón esperado del proyecto.
                  Respondé SOLO con JSON válido, sin texto extra:
                  {"autoCorrect": true|false|null, "score": 0-100, "feedback": "2-3 oraciones sobre el código: qué está bien, qué mejorar"}
                  true=correcto, false=incorrecto o no es código real, null=parcialmente correcto.
                  """
                : """
                  Sos un evaluador de ejercicios de .NET backend para un dev con base en React/TypeScript.
                  Calificá la respuesta del alumno. Respondé SOLO con JSON válido, sin texto extra:
                  {"autoCorrect": true|false|null, "score": 0-100, "feedback": "1-2 oraciones específicas"}
                  autoCorrect: true=correcto, false=incorrecto, null=parcial.
                  En el feedback, compará con React/TypeScript si es relevante.
                  """;

            var userMessage = $"""
                Ejercicio: {request.ExerciseId} ({request.ExerciseType})
                Pregunta: {request.Question}
                {(string.IsNullOrWhiteSpace(request.Code) ? "" : $"Código:\n{request.Code}\n")}Explicación esperada: {request.Explanation}
                Respuesta del alumno: {request.UserAnswer}
                """;

            var raw = await _anthropic.GradeAsync(system, userMessage);

            try
            {
                return Parse(raw);
            }
            catch (JsonException)
            {
                return Unevaluated();
            }
        }

        private static GradeExerciseResult Unevaluated() => new()
        {
            AutoCorrect = null,
            Score = null,
            Feedback = "No pudimos evaluar tu respuesta automáticamente. Volvé a enviarla en unos minutos."
        };

        private static GradeExerciseResult Parse(string raw)
        {
            var clean = raw.Trim()
                .TrimStart('`').TrimStart('j').TrimStart('s').TrimStart('o').TrimStart('n')
                .TrimEnd('`')
                .Trim();

            var start = clean.IndexOf('{');
            var end = clean.LastIndexOf('}');
            if (start >= 0 && end > start)
                clean = clean[start..(end + 1)];

            using var doc = JsonDocument.Parse(clean);
            var root = doc.RootElement;

            bool? autoCorrect = null;
            if (root.TryGetProperty("autoCorrect", out var ac) && ac.ValueKind != JsonValueKind.Null)
                autoCorrect = ac.GetBoolean();

            var score = root.TryGetProperty("score", out var sc) ? sc.GetInt32() : 0;
            var feedback = root.TryGetProperty("feedback", out var fb) ? fb.GetString() ?? "" : "";

            return new GradeExerciseResult
            {
                AutoCorrect = autoCorrect,
                Score = score,
                Feedback = feedback
            };
        }
    }
}
