using Asisya.Plantilla.Domain.Entities.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using Asisya.Plantilla.Infraestructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Asisya.Plantilla.Infraestructure.Repository.Learning
{
    public class OnboardingRepository : IOnboardingRepository
    {
        private readonly ApplicationDbContext _context;

        public OnboardingRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<OnboardingQuestion>> GetActiveQuestionsAsync()
        {
            return await _context.OnboardingQuestions
                .Where(q => q.IsActive)
                .Include(q => q.Options.OrderBy(o => o.Order))
                .OrderBy(q => q.Order)
                .ToListAsync();
        }

        public async Task<List<OnboardingQuestion>> GetAllQuestionsAsync()
        {
            return await _context.OnboardingQuestions
                .Include(q => q.Options.OrderBy(o => o.Order))
                .OrderBy(q => q.Order)
                .ToListAsync();
        }

        public async Task<OnboardingQuestion?> GetQuestionByIdAsync(long id)
        {
            return await _context.OnboardingQuestions
                .Include(q => q.Options.OrderBy(o => o.Order))
                .FirstOrDefaultAsync(q => q.Id == id);
        }

        public async Task AddQuestionAsync(OnboardingQuestion question)
        {
            await _context.OnboardingQuestions.AddAsync(question);
        }

        public async Task DeleteQuestionAsync(OnboardingQuestion question)
        {
            _context.OnboardingQuestions.Remove(question);
        }

        public async Task<StudentRoadmap?> GetStudentRoadmapAsync(long studentId)
        {
            return await _context.StudentRoadmaps
                .FirstOrDefaultAsync(r => r.StudentId == studentId);
        }

        public async Task UpsertStudentRoadmapAsync(StudentRoadmap roadmap)
        {
            var existing = await _context.StudentRoadmaps
                .FirstOrDefaultAsync(r => r.StudentId == roadmap.StudentId);

            if (existing == null)
            {
                await _context.StudentRoadmaps.AddAsync(roadmap);
            }
            else
            {
                existing.ProfileSummary = roadmap.ProfileSummary;
                existing.RoadmapJson = roadmap.RoadmapJson;
                existing.AnswersJson = roadmap.AnswersJson;
                existing.EstimatedWeeks = roadmap.EstimatedWeeks;
                existing.UpdatedAt = DateTime.Now;
            }
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
