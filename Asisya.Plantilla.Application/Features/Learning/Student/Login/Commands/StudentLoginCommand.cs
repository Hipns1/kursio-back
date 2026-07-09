using Asisya.Plantilla.Domain.Dto.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Student.Login.Commands
{
    public class StudentLoginCommand : IRequest<StudentLoginResult?>
    {
        public string AccessKey { get; set; }
    }
}
