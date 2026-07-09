using Asisya.Plantilla.Domain.Dto.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;
using System.Text.Json;

namespace Asisya.Plantilla.Application.Features.Learning.Admin.GetStudents.Queries
{
    public class GetStudentsQueryHandler : IRequestHandler<GetStudentsQuery, List<StudentSummaryResult>>
    {
        private readonly IStudentRepository _studentRepository;

        public GetStudentsQueryHandler(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<List<StudentSummaryResult>> Handle(GetStudentsQuery request, CancellationToken cancellationToken)
        {
            var students = await _studentRepository.GetAllWithProgressAsync();

            return students.Select(s =>
            {
                var (exercisesDone, lessonsRead, avgScore) = ParseProgress(s.Progress?.ProgressData);

                return new StudentSummaryResult
                {
                    Id = s.Id,
                    Name = s.Name,
                    DocumentNumber = s.DocumentNumber,
                    AccessKey = s.AccessKey,
                    IsActive = s.IsActive,
                    ExercisesDone = exercisesDone,
                    LessonsRead = lessonsRead,
                    AverageScore = avgScore,
                    CreatedAt = s.CreatedAt,
                    LastActivity = s.Progress?.LastUpdatedAt,
                    LastLessonAt = lessonsRead > 0 ? s.Progress?.LastUpdatedAt : null,
                    AllowedCourseIds = s.StudentCourses.Select(sc => sc.CourseId).ToList()
                };
            }).ToList();
        }

        private static (int exercises, int lessons, double? avgScore) ParseProgress(string? progressData)
        {
            if (string.IsNullOrWhiteSpace(progressData) || progressData == "{}")
                return (0, 0, null);

            try
            {
                using var doc = JsonDocument.Parse(progressData);
                var root = doc.RootElement;

                var exercises = 0;
                var scores = new List<double>();

                foreach (var prop in root.EnumerateObject())
                {
                    if (prop.Name == "__lessons") continue;

                    exercises++;

                    if (prop.Value.ValueKind == JsonValueKind.Object &&
                        prop.Value.TryGetProperty("score", out var scoreProp) &&
                        scoreProp.ValueKind != JsonValueKind.Null)
                    {
                        scores.Add(scoreProp.GetDouble());
                    }
                }

                var lessons = 0;
                if (root.TryGetProperty("__lessons", out var lessonsEl) &&
                    lessonsEl.ValueKind == JsonValueKind.Object)
                {
                    lessons = lessonsEl.EnumerateObject().Count();
                }

                double? avg = scores.Count > 0 ? Math.Round(scores.Average(), 1) : null;
                return (exercises, lessons, avg);
            }
            catch
            {
                return (0, 0, null);
            }
        }
    }
}
