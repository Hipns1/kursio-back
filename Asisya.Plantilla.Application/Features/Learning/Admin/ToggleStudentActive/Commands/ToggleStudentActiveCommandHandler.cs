using Asisya.Plantilla.Domain.Dto.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Admin.ToggleStudentActive.Commands
{
    public class ToggleStudentActiveCommandHandler : IRequestHandler<ToggleStudentActiveCommand, StudentSummaryResult>
    {
        private readonly IStudentRepository _studentRepository;

        public ToggleStudentActiveCommandHandler(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<StudentSummaryResult> Handle(ToggleStudentActiveCommand request, CancellationToken cancellationToken)
        {
            var student = await _studentRepository.GetByIdAsync(request.Id)
                ?? throw new KeyNotFoundException($"Student {request.Id} not found.");

            student.IsActive = !student.IsActive;
            await _studentRepository.SaveChangesAsync();

            return new StudentSummaryResult
            {
                Id = student.Id,
                Name = student.Name,
                DocumentNumber = student.DocumentNumber,
                AccessKey = student.AccessKey,
                IsActive = student.IsActive,
                ExercisesDone = 0,
                LessonsRead = 0,
                AverageScore = null,
                CreatedAt = student.CreatedAt,
                LastActivity = null,
                AllowedCourseIds = student.StudentCourses.Select(sc => sc.CourseId).ToList()
            };
        }
    }
}
