using Asisya.Plantilla.Domain.Dto.Learning;
using Asisya.Plantilla.Domain.Entities.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Common;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;
using LearningStudent = Asisya.Plantilla.Domain.Entities.Learning.Student;

namespace Asisya.Plantilla.Application.Features.Learning.Admin.CreateStudent.Commands
{
    public class CreateStudentCommandHandler : IRequestHandler<CreateStudentCommand, CreateStudentResult>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStudentRepository _studentRepository;
        private readonly IContentRepository _contentRepository;

        public CreateStudentCommandHandler(
            IUnitOfWork unitOfWork,
            IStudentRepository studentRepository,
            IContentRepository contentRepository)
        {
            _unitOfWork = unitOfWork;
            _studentRepository = studentRepository;
            _contentRepository = contentRepository;
        }

        public async Task<CreateStudentResult> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
        {
            var accessKey = await GenerateUniqueKeyAsync();

            var student = new LearningStudent
            {
                Name = request.Name.Trim(),
                DocumentNumber = request.DocumentNumber.Trim(),
                AccessKey = accessKey,
                IsActive = true
            };

            await _unitOfWork.Repository<LearningStudent>().AddAsync(student);
            await _unitOfWork.CompleteAsync();

            var courseIds = request.AllowedCourseIds.Any()
                ? request.AllowedCourseIds
                : (await _contentRepository.GetAllCoursesAsync()).Select(c => c.Id).ToList();

            foreach (var courseId in courseIds)
                await _contentRepository.AddStudentCourseAsync(new StudentCourse
                {
                    StudentId = student.Id,
                    CourseId = courseId
                });

            await _contentRepository.SaveChangesAsync();

            return new CreateStudentResult
            {
                Id = student.Id,
                Name = student.Name,
                DocumentNumber = student.DocumentNumber,
                AccessKey = student.AccessKey
            };
        }

        private async Task<string> GenerateUniqueKeyAsync()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var rng = Random.Shared;
            string key;

            do
            {
                var part = new string(Enumerable.Range(0, 8).Select(_ => chars[rng.Next(chars.Length)]).ToArray());
                key = $"NET-{part}";
            }
            while (await _studentRepository.AccessKeyExistsAsync(key));

            return key;
        }
    }
}
