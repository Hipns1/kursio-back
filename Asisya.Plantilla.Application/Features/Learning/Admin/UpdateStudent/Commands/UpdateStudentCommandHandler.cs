using Asisya.Plantilla.Domain.Dto.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Admin.UpdateStudent.Commands
{
    public class UpdateStudentCommandHandler : IRequestHandler<UpdateStudentCommand, StudentSummaryResult>
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IContentRepository _contentRepository;

        public UpdateStudentCommandHandler(IStudentRepository studentRepository, IContentRepository contentRepository)
        {
            _studentRepository = studentRepository;
            _contentRepository = contentRepository;
        }

        public async Task<StudentSummaryResult> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
        {
            var student = await _studentRepository.GetByIdAsync(request.Id)
                ?? throw new KeyNotFoundException($"Student {request.Id} not found.");

            student.Name = request.Name.Trim();
            student.DocumentNumber = request.DocumentNumber.Trim();
            student.IsActive = request.IsActive;

            var courseIds = request.AllowedCourseIds.Any()
                ? request.AllowedCourseIds
                : (await _contentRepository.GetAllCoursesAsync()).Select(c => c.Id).ToList();

            await _studentRepository.ReplaceStudentCoursesAsync(student.Id, courseIds);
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
                AllowedCourseIds = courseIds
            };
        }
    }
}
