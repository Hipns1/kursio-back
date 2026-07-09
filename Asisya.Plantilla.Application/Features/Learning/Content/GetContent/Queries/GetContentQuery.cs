using Asisya.Plantilla.Domain.Dto.Learning;
using MediatR;

namespace Asisya.Plantilla.Application.Features.Learning.Content.GetContent.Queries
{
    public class GetContentQuery : IRequest<CourseContentResult>
    {
        public long? StudentId { get; set; }
    }
}
