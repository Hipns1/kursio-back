namespace Asisya.Plantilla.Domain.Dto.Learning
{
    public class StudentSummaryResult
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string DocumentNumber { get; set; }
        public string AccessKey { get; set; }
        public bool IsActive { get; set; }
        public int ExercisesDone { get; set; }
        public int LessonsRead { get; set; }
        public double? AverageScore { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastActivity { get; set; }
        public DateTime? LastLessonAt { get; set; }
        public List<long> AllowedCourseIds { get; set; } = new();
    }
}
