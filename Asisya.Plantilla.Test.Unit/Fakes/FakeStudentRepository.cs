using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using StudentEntity = Asisya.Plantilla.Domain.Entities.Learning.Student;

namespace Asisya.Plantilla.Test.Unit.Fakes
{
    public sealed class FakeStudentRepository : IStudentRepository
    {
        private readonly StudentEntity? _studentToReturn;
        private readonly Func<string, bool>? _accessKeyExists;

        public FakeStudentRepository(StudentEntity? studentToReturn = null, Func<string, bool>? accessKeyExists = null)
        {
            _studentToReturn = studentToReturn;
            _accessKeyExists = accessKeyExists;
        }

        public List<string> AccessKeysQueried { get; } = new();
        public List<string> AccessKeysCheckedForExistence { get; } = new();

        public Task<StudentEntity?> GetByAccessKeyAsync(string accessKey)
        {
            AccessKeysQueried.Add(accessKey);
            return Task.FromResult(_studentToReturn);
        }

        public Task<bool> AccessKeyExistsAsync(string accessKey)
        {
            AccessKeysCheckedForExistence.Add(accessKey);
            return Task.FromResult(_accessKeyExists?.Invoke(accessKey) ?? false);
        }

        public Task<List<StudentEntity>> GetAllWithProgressAsync() => throw new NotImplementedException();
        public Task<StudentEntity?> GetByIdAsync(long id) => throw new NotImplementedException();
        public Task DeleteStudentAsync(StudentEntity student) => throw new NotImplementedException();
        public Task ReplaceStudentCoursesAsync(long studentId, List<long> courseIds) => throw new NotImplementedException();
        public Task SaveChangesAsync() => Task.CompletedTask;
    }
}
