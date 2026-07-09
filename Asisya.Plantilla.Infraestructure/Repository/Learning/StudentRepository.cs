using Asisya.Plantilla.Domain.Entities.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using Asisya.Plantilla.Infraestructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Asisya.Plantilla.Infraestructure.Repository.Learning
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _context;

        public StudentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Student?> GetByAccessKeyAsync(string accessKey)
            => await _context.Students
                .Include(s => s.StudentCourses)
                .FirstOrDefaultAsync(s => s.AccessKey == accessKey && s.IsActive);

        public async Task<List<Student>> GetAllWithProgressAsync()
            => await _context.Students
                .Include(s => s.Progress)
                .Include(s => s.StudentCourses)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();

        public async Task<bool> AccessKeyExistsAsync(string accessKey)
            => await _context.Students.AnyAsync(s => s.AccessKey == accessKey);

        public async Task<Student?> GetByIdAsync(long id)
            => await _context.Students
                .Include(s => s.StudentCourses)
                .FirstOrDefaultAsync(s => s.Id == id);

        public async Task DeleteStudentAsync(Student student)
            => _context.Students.Remove(student);

        public async Task ReplaceStudentCoursesAsync(long studentId, List<long> courseIds)
        {
            var existing = await _context.StudentCourses
                .Where(sc => sc.StudentId == studentId)
                .ToListAsync();
            _context.StudentCourses.RemoveRange(existing);
            foreach (var courseId in courseIds)
                _context.StudentCourses.Add(new StudentCourse { StudentId = studentId, CourseId = courseId });
        }

        public async Task SaveChangesAsync()
            => await _context.SaveChangesAsync();
    }
}
