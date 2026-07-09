using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Student.Progress.SaveProgress.Commands
{
    public class SaveProgressCommand : IRequest<bool>
    {
        public long StudentId { get; set; }
        public string ProgressData { get; set; }
    }
}
