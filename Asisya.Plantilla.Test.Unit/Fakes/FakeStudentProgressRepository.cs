using Asisya.Plantilla.Domain.Entities.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;

namespace Asisya.Plantilla.Test.Unit.Fakes
{
    public sealed class FakeStudentProgressRepository : IStudentProgressRepository
    {
        private readonly StudentProgress? _existing;

        public FakeStudentProgressRepository(StudentProgress? existing = null) => _existing = existing;

        public List<(long StudentId, string ProgressData)> Upserts { get; } = new();
        public List<long> TouchedStudentIds { get; } = new();

        public Task<StudentProgress?> GetByStudentIdAsync(long studentId) => Task.FromResult(_existing);

        public Task UpsertAsync(long studentId, string progressData)
        {
            Upserts.Add((studentId, progressData));
            return Task.CompletedTask;
        }

        public Task TouchLastActivityAsync(long studentId)
        {
            TouchedStudentIds.Add(studentId);
            return Task.CompletedTask;
        }
    }
}
