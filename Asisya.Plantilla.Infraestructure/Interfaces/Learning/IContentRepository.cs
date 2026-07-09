using Asisya.Plantilla.Domain.Entities.Learning;

namespace Asisya.Plantilla.Infraestructure.Interfaces.Learning
{
    public interface IContentRepository
    {
        // Courses
        Task<bool> CourseExistsAsync(string slug);
        Task<Course?> GetCourseBySlugAsync(string slug);
        Task AddCourseAsync(Course course);
        Task<Course?> GetCourseByIdAsync(long id);
        Task<List<Course>> GetAllCoursesAsync();
        Task<List<Course>> GetAllCoursesWithPhasesAsync();
        Task<List<Course>> GetCoursesByStudentIdAsync(long studentId);
        Task AddStudentCourseAsync(StudentCourse studentCourse);

        // Phases (legacy & admin)
        Task<List<Phase>> GetAllPhasesWithContentAsync();
        Task<Phase?> GetPhaseByOrderAsync(int order, long courseId);
        Task<bool> HasSeedDataAsync();
        Task AddPhaseAsync(Phase phase);

        // Exercises & Lessons (admin CRUD)
        Task AddExerciseAsync(Exercise exercise);
        Task AddLessonAsync(Lesson lesson);
        Task<Exercise?> GetExerciseBySlugAsync(string slugId);
        Task<Lesson?> GetLessonBySlugAsync(string slugId);
        Task<Phase?> GetPhaseByIdAsync(long id);
        Task DeleteExerciseAsync(Exercise exercise);
        Task DeleteLessonAsync(Lesson lesson);
        Task DeleteCourseAsync(Course course);
        Task DeletePhaseAsync(Phase phase);
        Task<int> GetMaxExerciseOrderForPhaseAsync(long phaseId);
        Task<int> GetMaxLessonOrderForPhaseAsync(long phaseId);
        Task<int> GetMaxPhaseOrderForCourseAsync(long courseId);
        Task SaveChangesAsync();
    }
}
