namespace Asisya.Plantilla.Domain.Dto.Learning
{
    public class OnboardingOptionResult
    {
        public long Id { get; set; }
        public string Text { get; set; }
        public int Order { get; set; }
    }

    public class OnboardingQuestionResult
    {
        public long Id { get; set; }
        public string Text { get; set; }
        public int Order { get; set; }
        public bool IsActive { get; set; }
        public bool IsDefault { get; set; }
        public List<OnboardingOptionResult> Options { get; set; } = new();
    }

    public class RoadmapCourseItem
    {
        public string Slug { get; set; }
        public string Reason { get; set; }
        public int Priority { get; set; }
    }

    public class StudentRoadmapResult
    {
        public string ProfileSummary { get; set; }
        public int EstimatedWeeks { get; set; }
        public List<RoadmapCourseItem> Courses { get; set; } = new();
    }

    public class SubmitOnboardingRequest
    {
        public List<OnboardingAnswerItem> Answers { get; set; } = new();
    }

    public class OnboardingAnswerItem
    {
        public long QuestionId { get; set; }
        public long OptionId { get; set; }
    }
}
