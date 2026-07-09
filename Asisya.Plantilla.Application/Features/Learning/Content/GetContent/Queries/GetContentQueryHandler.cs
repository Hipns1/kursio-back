using Asisya.Plantilla.Domain.Dto.Learning;
using Asisya.Plantilla.Domain.Entities.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;
using System.Text.Json;

namespace Asisya.Plantilla.Application.Features.Learning.Content.GetContent.Queries
{
    public class GetContentQueryHandler : IRequestHandler<GetContentQuery, CourseContentResult>
    {
        private readonly IContentRepository _contentRepository;

        public GetContentQueryHandler(IContentRepository contentRepository)
        {
            _contentRepository = contentRepository;
        }

        public async Task<CourseContentResult> Handle(GetContentQuery request, CancellationToken cancellationToken)
        {
            var courses = request.StudentId.HasValue
                ? await _contentRepository.GetCoursesByStudentIdAsync(request.StudentId.Value)
                : await _contentRepository.GetAllCoursesWithPhasesAsync();

            return new CourseContentResult
            {
                Courses = courses.Select(MapCourse).ToList()
            };
        }

        private static CourseResult MapCourse(Course c) => new()
        {
            Id = c.Id,
            Slug = c.Slug,
            Name = c.Name,
            Description = c.Description,
            Icon = c.Icon,
            Color = c.Color,
            Order = c.Order,
            Prerequisites = c.Prerequisites,
            Phases = c.Phases.Select(p => new PhaseContentResult
            {
                Id = p.Order,
                DbId = p.Id,
                Name = p.Name,
                Icon = p.Icon,
                Lessons = p.Lessons.Select(l => new LessonContentResult
                {
                    Id = l.SlugId,
                    Phase = p.Order,
                    Title = l.Title,
                    Blocks = JsonSerializer.Deserialize<JsonElement[]>(l.BlocksJson) ?? Array.Empty<JsonElement>()
                }).ToList(),
                Exercises = p.Exercises.Select(e => new ExerciseContentResult
                {
                    Id = e.SlugId,
                    Phase = p.Order,
                    Type = e.ExerciseType,
                    Question = e.Question,
                    Code = e.Code,
                    Options = e.OptionsJson != null ? JsonSerializer.Deserialize<string[]>(e.OptionsJson) : null,
                    Correct = e.CorrectIndex,
                    Keywords = e.KeywordsJson != null ? JsonSerializer.Deserialize<string[]>(e.KeywordsJson) : null,
                    Blanks = e.BlanksJson != null ? JsonSerializer.Deserialize<string[]>(e.BlanksJson) : null,
                    Explanation = e.Explanation,
                    IsDefault = e.IsDefault
                }).ToList()
            }).ToList()
        };
    }
}
