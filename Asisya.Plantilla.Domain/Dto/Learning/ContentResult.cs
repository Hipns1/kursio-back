using System.Text.Json;

namespace Asisya.Plantilla.Domain.Dto.Learning
{
    public class CourseContentResult
    {
        public List<CourseResult> Courses { get; set; } = new();
    }

    public class CourseResult
    {
        public long Id { get; set; }
        public string Slug { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public string Color { get; set; }
        public int Order { get; set; }
        public string[]? Prerequisites { get; set; }
        public List<PhaseContentResult> Phases { get; set; } = new();
    }

    public class CourseSummaryResult
    {
        public long Id { get; set; }
        public string Slug { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public string Color { get; set; }
        public int Order { get; set; }
        public string[]? Prerequisites { get; set; }
    }

    public class PhaseContentResult
    {
        public int Id { get; set; }
        public long DbId { get; set; }
        public string Name { get; set; }
        public string Icon { get; set; }
        public List<LessonContentResult> Lessons { get; set; } = new();
        public List<ExerciseContentResult> Exercises { get; set; } = new();
    }

    public class LessonContentResult
    {
        public string Id { get; set; }
        public int Phase { get; set; }
        public string Title { get; set; }
        public JsonElement[] Blocks { get; set; }
    }

    public class ExerciseContentResult
    {
        public string Id { get; set; }
        public int Phase { get; set; }
        public string Type { get; set; }
        public string Question { get; set; }
        public string? Code { get; set; }
        public string[]? Options { get; set; }
        public int? Correct { get; set; }
        public string[]? Keywords { get; set; }
        public string[]? Blanks { get; set; }
        public string Explanation { get; set; }
        public bool IsDefault { get; set; }
    }
}
