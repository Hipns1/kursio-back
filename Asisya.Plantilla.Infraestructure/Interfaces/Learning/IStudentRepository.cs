using Asisya.Plantilla.Domain.Entities.Learning;

namespace Asisya.Plantilla.Infraestructure.Interfaces.Learning
{
    public interface IStudentRepository
    {
        Task<Student?> GetByAccessKeyAsync(string accessKey);
        Task<List<Student>> GetAllWithProgressAsync();
        Task<bool> AccessKeyExistsAsync(string accessKey);
        Task<Student?> GetByIdAsync(long id);
        Task DeleteStudentAsync(Student student);
        Task ReplaceStudentCoursesAsync(long studentId, List<long> courseIds);
        Task SaveChangesAsync();
    }
}
