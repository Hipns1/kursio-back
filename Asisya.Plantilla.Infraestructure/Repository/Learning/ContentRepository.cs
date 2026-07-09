using Asisya.Plantilla.Domain.Entities.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using Asisya.Plantilla.Infraestructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Asisya.Plantilla.Infraestructure.Repository.Learning
{
    public class ContentRepository : IContentRepository
    {
        private readonly ApplicationDbContext _context;

        public ContentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // ── Courses ────────────────────────────────────────────────────

        public async Task<bool> CourseExistsAsync(string slug)
            => await _context.Courses.AnyAsync(c => c.Slug == slug);

        public async Task<Course?> GetCourseBySlugAsync(string slug)
            => await _context.Courses.FirstOrDefaultAsync(c => c.Slug == slug);

        public async Task AddCourseAsync(Course course)
            => await _context.Courses.AddAsync(course);

        public async Task<Course?> GetCourseByIdAsync(long id)
            => await _context.Courses.FirstOrDefaultAsync(c => c.Id == id);

        public async Task<List<Course>> GetAllCoursesAsync()
            => await _context.Courses
                .OrderBy(c => c.Order)
                .ToListAsync();

        public async Task<List<Course>> GetAllCoursesWithPhasesAsync()
            => await _context.Courses
                .Include(c => c.Phases.OrderBy(p => p.Order))
                    .ThenInclude(p => p.Lessons.OrderBy(l => l.Order))
                .Include(c => c.Phases.OrderBy(p => p.Order))
                    .ThenInclude(p => p.Exercises.OrderBy(e => e.Order))
                .OrderBy(c => c.Order)
                .ToListAsync();

        public async Task<List<Course>> GetCoursesByStudentIdAsync(long studentId)
            => await _context.Courses
                .Where(c => c.StudentCourses.Any(sc => sc.StudentId == studentId))
                .Include(c => c.Phases.OrderBy(p => p.Order))
                    .ThenInclude(p => p.Lessons.OrderBy(l => l.Order))
                .Include(c => c.Phases.OrderBy(p => p.Order))
                    .ThenInclude(p => p.Exercises.OrderBy(e => e.Order))
                .OrderBy(c => c.Order)
                .ToListAsync();

        public async Task AddStudentCourseAsync(StudentCourse studentCourse)
            => await _context.StudentCourses.AddAsync(studentCourse);

        // ── Phases ─────────────────────────────────────────────────────

        public async Task<List<Phase>> GetAllPhasesWithContentAsync()
            => await _context.Phases
                .Include(p => p.Lessons.OrderBy(l => l.Order))
                .Include(p => p.Exercises.OrderBy(e => e.Order))
                .OrderBy(p => p.Order)
                .ToListAsync();

        public async Task<Phase?> GetPhaseByOrderAsync(int order, long courseId)
            => await _context.Phases.FirstOrDefaultAsync(p => p.Order == order && p.CourseId == courseId);

        public async Task<bool> HasSeedDataAsync()
            => await _context.Phases.AnyAsync(p => p.IsDefault);

        public async Task AddPhaseAsync(Phase phase)
            => await _context.Phases.AddAsync(phase);

        // ── Exercises & Lessons ────────────────────────────────────────

        public async Task AddExerciseAsync(Exercise exercise)
            => await _context.Exercises.AddAsync(exercise);

        public async Task<Exercise?> GetExerciseBySlugAsync(string slugId)
            => await _context.Exercises.FirstOrDefaultAsync(e => e.SlugId == slugId);

        public async Task<Lesson?> GetLessonBySlugAsync(string slugId)
            => await _context.Lessons.FirstOrDefaultAsync(l => l.SlugId == slugId);

        public async Task<Phase?> GetPhaseByIdAsync(long id)
            => await _context.Phases.FirstOrDefaultAsync(p => p.Id == id);

        public async Task AddLessonAsync(Lesson lesson)
            => await _context.Lessons.AddAsync(lesson);

        public async Task DeleteExerciseAsync(Exercise exercise)
            => _context.Exercises.Remove(exercise);

        public async Task DeleteLessonAsync(Lesson lesson)
            => _context.Lessons.Remove(lesson);

        public async Task DeleteCourseAsync(Course course)
            => _context.Courses.Remove(course);

        public async Task DeletePhaseAsync(Phase phase)
            => _context.Phases.Remove(phase);

        public async Task<int> GetMaxExerciseOrderForPhaseAsync(long phaseId)
        {
            var max = await _context.Exercises
                .Where(e => e.PhaseId == phaseId)
                .MaxAsync(e => (int?)e.Order);
            return max ?? 0;
        }

        public async Task<int> GetMaxLessonOrderForPhaseAsync(long phaseId)
        {
            var max = await _context.Lessons
                .Where(l => l.PhaseId == phaseId)
                .MaxAsync(l => (int?)l.Order);
            return max ?? 0;
        }

        public async Task<int> GetMaxPhaseOrderForCourseAsync(long courseId)
        {
            var max = await _context.Phases
                .Where(p => p.CourseId == courseId)
                .MaxAsync(p => (int?)p.Order);
            return max ?? 0;
        }

        public async Task SaveChangesAsync()
            => await _context.SaveChangesAsync();
    }
}
