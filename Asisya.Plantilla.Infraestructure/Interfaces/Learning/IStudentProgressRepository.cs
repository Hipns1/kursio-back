using Asisya.Plantilla.Domain.Entities.Learning;

namespace Asisya.Plantilla.Infraestructure.Interfaces.Learning
{
    public interface IStudentProgressRepository
    {
        Task<StudentProgress?> GetByStudentIdAsync(long studentId);
        Task UpsertAsync(long studentId, string progressData);
        Task TouchLastActivityAsync(long studentId);
    }
}
