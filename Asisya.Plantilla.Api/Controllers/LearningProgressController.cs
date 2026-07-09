using Asisya.Plantilla.Application.Features.Learning.Student.Progress.GetProgress.Queries;
using Asisya.Plantilla.Application.Features.Learning.Student.Progress.SaveProgress.Commands;
using Asisya.Plantilla.Domain.Dto.Learning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Asisya.Plantilla.Api.Controllers
{
    [ApiController]
    [Route("v1/learning/progress")]
    [Authorize(Roles = "Student")]
    public class LearningProgressController : ControllerBase
    {
        private readonly IMediator _mediator;

        public LearningProgressController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<StudentProgressResult>> GetProgress()
        {
            var studentId = GetStudentId();
            if (studentId is null) return Unauthorized();

            var result = await _mediator.Send(new GetProgressQuery { StudentId = studentId.Value });
            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> SaveProgress([FromBody] SaveProgressRequest request)
        {
            var studentId = GetStudentId();
            if (studentId is null) return Unauthorized();

            await _mediator.Send(new SaveProgressCommand
            {
                StudentId = studentId.Value,
                ProgressData = request.ProgressData
            });

            return NoContent();
        }

        private long? GetStudentId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return long.TryParse(claim, out var id) ? id : null;
        }
    }

    public record SaveProgressRequest(string ProgressData);
}
