using Asisya.Plantilla.Domain.Entities.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;

namespace Asisya.Plantilla.Test.Unit.Fakes
{
    public sealed class FakeOnboardingRepository : IOnboardingRepository
    {
        private readonly List<OnboardingQuestion> _activeQuestions;

        public FakeOnboardingRepository(params OnboardingQuestion[] activeQuestions)
            => _activeQuestions = activeQuestions.ToList();

        public List<StudentRoadmap> RoadmapsUpserted { get; } = new();
        public int SaveChangesCallCount { get; private set; }

        public Task<List<OnboardingQuestion>> GetActiveQuestionsAsync() => Task.FromResult(_activeQuestions.ToList());

        public Task UpsertStudentRoadmapAsync(StudentRoadmap roadmap)
        {
            RoadmapsUpserted.Add(roadmap);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync()
        {
            SaveChangesCallCount++;
            return Task.CompletedTask;
        }

        public Task<List<OnboardingQuestion>> GetAllQuestionsAsync() => throw new NotImplementedException();
        public Task<OnboardingQuestion?> GetQuestionByIdAsync(long id) => throw new NotImplementedException();
        public Task AddQuestionAsync(OnboardingQuestion question) => throw new NotImplementedException();
        public Task DeleteQuestionAsync(OnboardingQuestion question) => throw new NotImplementedException();
        public Task<StudentRoadmap?> GetStudentRoadmapAsync(long studentId) => throw new NotImplementedException();
    }
}
