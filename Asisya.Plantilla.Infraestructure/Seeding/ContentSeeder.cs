using Asisya.Plantilla.Domain.Entities.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Reflection;
using System.Text.Json;

namespace Asisya.Plantilla.Infraestructure.Seeding
{
    public class ContentSeeder : IHostedService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ContentSeeder> _logger;

        public ContentSeeder(IServiceScopeFactory scopeFactory, ILogger<ContentSeeder> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var repo = scope.ServiceProvider.GetRequiredService<IContentRepository>();

            var json = ReadEmbeddedJson();
            if (json == null)
            {
                _logger.LogError("DefaultContent.json embedded resource not found.");
                return;
            }

            var doc = JsonDocument.Parse(json);

            // Support new courses[] format
            if (doc.RootElement.TryGetProperty("courses", out var coursesArray))
            {
                foreach (var courseEl in coursesArray.EnumerateArray())
                {
                    var slug = courseEl.GetProperty("slug").GetString()!;

                    if (await repo.CourseExistsAsync(slug))
                    {
                        await SyncCoursePrerequisitesAsync(repo, courseEl, slug);
                        continue;
                    }

                    await SeedCourseAsync(repo, courseEl, slug);
                }
            }
            else if (doc.RootElement.TryGetProperty("phases", out var phasesArray))
            {
                // Legacy: phases at root — skip entirely, migration already created the course
                _logger.LogInformation("Legacy DefaultContent.json format detected — phases already seeded via migration.");
            }
        }

        private async Task SyncCoursePrerequisitesAsync(IContentRepository repo, JsonElement courseEl, string slug)
        {
            string[]? prerequisites = null;
            if (courseEl.TryGetProperty("prerequisites", out var prereqEl) &&
                prereqEl.ValueKind == JsonValueKind.Array)
            {
                prerequisites = prereqEl.EnumerateArray()
                    .Select(e => e.GetString()!)
                    .Where(s => !string.IsNullOrEmpty(s))
                    .ToArray();
            }

            var course = await repo.GetCourseBySlugAsync(slug);
            if (course == null) return;

            var newValue = prerequisites?.Length > 0 ? prerequisites : null;
            var currentJson = course.Prerequisites == null ? null : string.Join(",", course.Prerequisites);
            var newJson = newValue == null ? null : string.Join(",", newValue);

            if (currentJson == newJson)
            {
                _logger.LogInformation("Course '{Slug}' prerequisites unchanged — skipping.", slug);
                return;
            }

            course.Prerequisites = newValue;
            await repo.SaveChangesAsync();
            _logger.LogInformation("Course '{Slug}' prerequisites updated.", slug);
        }

        private async Task SeedCourseAsync(IContentRepository repo, JsonElement courseEl, string slug)
        {
            string[]? prerequisites = null;
            if (courseEl.TryGetProperty("prerequisites", out var prereqEl) &&
                prereqEl.ValueKind == JsonValueKind.Array)
            {
                prerequisites = prereqEl.EnumerateArray()
                    .Select(e => e.GetString()!)
                    .Where(s => !string.IsNullOrEmpty(s))
                    .ToArray();
            }

            var course = new Course
            {
                Slug = slug,
                Name = courseEl.GetProperty("name").GetString()!,
                Description = courseEl.GetProperty("description").GetString()!,
                Icon = courseEl.GetProperty("icon").GetString()!,
                Color = courseEl.GetProperty("color").GetString()!,
                Order = courseEl.GetProperty("order").GetInt32(),
                IsDefault = true,
                Prerequisites = prerequisites?.Length > 0 ? prerequisites : null
            };

            await repo.AddCourseAsync(course);
            await repo.SaveChangesAsync();

            _logger.LogInformation("Seeding course '{Slug}'...", slug);

            var phasesArray = courseEl.GetProperty("phases");
            foreach (var phaseEl in phasesArray.EnumerateArray())
            {
                var phase = new Phase
                {
                    CourseId = course.Id,
                    Order = phaseEl.GetProperty("order").GetInt32(),
                    Name = phaseEl.GetProperty("name").GetString()!,
                    Icon = phaseEl.GetProperty("icon").GetString()!,
                    IsDefault = true
                };

                await repo.AddPhaseAsync(phase);
                await repo.SaveChangesAsync();

                var lessonsArray = phaseEl.GetProperty("lessons");
                foreach (var lessonEl in lessonsArray.EnumerateArray())
                {
                    var blocks = lessonEl.GetProperty("blocks");
                    var lesson = new Lesson
                    {
                        SlugId = lessonEl.GetProperty("slugId").GetString()!,
                        PhaseId = phase.Id,
                        Title = lessonEl.GetProperty("title").GetString()!,
                        BlocksJson = blocks.GetRawText(),
                        Order = lessonEl.GetProperty("order").GetInt32(),
                        IsDefault = true
                    };
                    phase.Lessons.Add(lesson);
                }

                var exercisesArray = phaseEl.GetProperty("exercises");
                foreach (var exEl in exercisesArray.EnumerateArray())
                {
                    var exercise = new Exercise
                    {
                        SlugId = exEl.GetProperty("slugId").GetString()!,
                        PhaseId = phase.Id,
                        ExerciseType = exEl.GetProperty("type").GetString()!,
                        Question = exEl.GetProperty("question").GetString()!,
                        Explanation = exEl.GetProperty("explanation").GetString()!,
                        Order = exEl.GetProperty("order").GetInt32(),
                        IsDefault = true
                    };

                    if (exEl.TryGetProperty("code", out var codeEl))
                        exercise.Code = codeEl.GetString();

                    if (exEl.TryGetProperty("options", out var optEl) && optEl.ValueKind != JsonValueKind.Null)
                        exercise.OptionsJson = optEl.GetRawText();

                    if (exEl.TryGetProperty("correct", out var correctEl) && correctEl.ValueKind != JsonValueKind.Null)
                        exercise.CorrectIndex = correctEl.GetInt32();

                    if (exEl.TryGetProperty("keywords", out var kwEl) && kwEl.ValueKind != JsonValueKind.Null)
                        exercise.KeywordsJson = kwEl.GetRawText();

                    if (exEl.TryGetProperty("blanks", out var blEl) && blEl.ValueKind != JsonValueKind.Null)
                        exercise.BlanksJson = blEl.GetRawText();

                    phase.Exercises.Add(exercise);
                }

                await repo.SaveChangesAsync();
                _logger.LogInformation("  Seeded phase {Order}: {Name}", phase.Order, phase.Name);
            }

            _logger.LogInformation("Course '{Slug}' seeded successfully.", slug);
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

        private static string? ReadEmbeddedJson()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var resourceName = assembly.GetManifestResourceNames()
                .FirstOrDefault(n => n.EndsWith("DefaultContent.json", StringComparison.OrdinalIgnoreCase));

            if (resourceName == null) return null;

            using var stream = assembly.GetManifestResourceStream(resourceName);
            if (stream == null) return null;

            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }
    }
}
