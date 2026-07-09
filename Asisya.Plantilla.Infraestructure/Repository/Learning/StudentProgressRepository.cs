using Asisya.Plantilla.Domain.Entities.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using Asisya.Plantilla.Infraestructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Asisya.Plantilla.Infraestructure.Repository.Learning
{
    public class StudentProgressRepository : IStudentProgressRepository
    {
        private readonly ApplicationDbContext _context;

        public StudentProgressRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<StudentProgress?> GetByStudentIdAsync(long studentId)
            => await _context.StudentProgress
                .FirstOrDefaultAsync(p => p.StudentId == studentId);

        public async Task UpsertAsync(long studentId, string progressData)
        {
            var existing = await _context.StudentProgress
                .FirstOrDefaultAsync(p => p.StudentId == studentId);

            if (existing is null)
            {
                _context.StudentProgress.Add(new StudentProgress
                {
                    StudentId = studentId,
                    ProgressData = progressData,
                    LastUpdatedAt = DateTime.UtcNow
                });
            }
            else
            {
                existing.ProgressData = progressData;
                existing.LastUpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
        }

        public async Task TouchLastActivityAsync(long studentId)
        {
            var existing = await _context.StudentProgress
                .FirstOrDefaultAsync(p => p.StudentId == studentId);

            if (existing is null)
            {
                _context.StudentProgress.Add(new StudentProgress
                {
                    StudentId = studentId,
                    ProgressData = "{}",
                    LastUpdatedAt = DateTime.UtcNow
                });
            }
            else
            {
                existing.LastUpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
        }
    }
}
