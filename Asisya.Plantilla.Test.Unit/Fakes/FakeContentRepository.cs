using Asisya.Plantilla.Domain.Entities.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;

namespace Asisya.Plantilla.Test.Unit.Fakes
{
    public sealed class FakeContentRepository : IContentRepository
    {
        private readonly List<Course> _courses;

        public FakeContentRepository(params Course[] courses) => _courses = courses.ToList();

        public List<StudentCourse> StudentCoursesAdded { get; } = new();
        public int SaveChangesCallCount { get; private set; }

        public Task<List<Course>> GetAllCoursesAsync() => Task.FromResult(_courses.ToList());

        public Task AddStudentCourseAsync(StudentCourse studentCourse)
        {
            StudentCoursesAdded.Add(studentCourse);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync()
        {
            SaveChangesCallCount++;
            return Task.CompletedTask;
        }

        public Task<bool> CourseExistsAsync(string slug) => throw new NotImplementedException();
        public Task<Course?> GetCourseBySlugAsync(string slug) => throw new NotImplementedException();
        public Task AddCourseAsync(Course course) => throw new NotImplementedException();
        public Task<Course?> GetCourseByIdAsync(long id) => throw new NotImplementedException();
        public Task<List<Course>> GetAllCoursesWithPhasesAsync() => throw new NotImplementedException();
        public Task<List<Course>> GetCoursesByStudentIdAsync(long studentId) => throw new NotImplementedException();
        public Task<List<Phase>> GetAllPhasesWithContentAsync() => throw new NotImplementedException();
        public Task<Phase?> GetPhaseByOrderAsync(int order, long courseId) => throw new NotImplementedException();
        public Task<bool> HasSeedDataAsync() => throw new NotImplementedException();
        public Task AddPhaseAsync(Phase phase) => throw new NotImplementedException();
        public Task AddExerciseAsync(Exercise exercise) => throw new NotImplementedException();
        public Task AddLessonAsync(Lesson lesson) => throw new NotImplementedException();
        public Task<Exercise?> GetExerciseBySlugAsync(string slugId) => throw new NotImplementedException();
        public Task<Lesson?> GetLessonBySlugAsync(string slugId) => throw new NotImplementedException();
        public Task<Phase?> GetPhaseByIdAsync(long id) => throw new NotImplementedException();
        public Task DeleteExerciseAsync(Exercise exercise) => throw new NotImplementedException();
        public Task DeleteLessonAsync(Lesson lesson) => throw new NotImplementedException();
        public Task DeleteCourseAsync(Course course) => throw new NotImplementedException();
        public Task DeletePhaseAsync(Phase phase) => throw new NotImplementedException();
        public Task<int> GetMaxExerciseOrderForPhaseAsync(long phaseId) => throw new NotImplementedException();
        public Task<int> GetMaxLessonOrderForPhaseAsync(long phaseId) => throw new NotImplementedException();
        public Task<int> GetMaxPhaseOrderForCourseAsync(long courseId) => throw new NotImplementedException();
    }
}
