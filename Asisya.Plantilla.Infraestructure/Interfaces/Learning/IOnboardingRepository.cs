using Asisya.Plantilla.Domain.Entities.Learning;

namespace Asisya.Plantilla.Infraestructure.Interfaces.Learning
{
    public interface IOnboardingRepository
    {
        Task<List<OnboardingQuestion>> GetActiveQuestionsAsync();
        Task<List<OnboardingQuestion>> GetAllQuestionsAsync();
        Task<OnboardingQuestion?> GetQuestionByIdAsync(long id);
        Task AddQuestionAsync(OnboardingQuestion question);
        Task DeleteQuestionAsync(OnboardingQuestion question);
        Task<StudentRoadmap?> GetStudentRoadmapAsync(long studentId);
        Task UpsertStudentRoadmapAsync(StudentRoadmap roadmap);
        Task SaveChangesAsync();
    }
}
