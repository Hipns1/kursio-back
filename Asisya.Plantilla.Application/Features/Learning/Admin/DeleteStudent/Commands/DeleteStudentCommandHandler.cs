using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Admin.DeleteStudent.Commands
{
    public class DeleteStudentCommandHandler : IRequestHandler<DeleteStudentCommand, Unit>
    {
        private readonly IStudentRepository _studentRepository;

        public DeleteStudentCommandHandler(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<Unit> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
        {
            var student = await _studentRepository.GetByIdAsync(request.Id)
                ?? throw new KeyNotFoundException($"Student {request.Id} not found.");

            await _studentRepository.DeleteStudentAsync(student);
            await _studentRepository.SaveChangesAsync();

            return Unit.Value;
        }
    }
}
