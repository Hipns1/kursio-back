using Asisya.Plantilla.Application.Features.Learning.Content.Admin.AddExercise.Commands;
using Asisya.Plantilla.Application.Features.Learning.Content.Admin.AddLesson.Commands;
using Asisya.Plantilla.Application.Features.Learning.Content.Admin.DeleteExercise.Commands;
using Asisya.Plantilla.Application.Features.Learning.Content.Admin.DeleteLesson.Commands;
using Asisya.Plantilla.Application.Features.Learning.Content.Admin.UpdateExercise.Commands;
using Asisya.Plantilla.Application.Features.Learning.Content.Admin.UpdateLesson.Commands;
using Asisya.Plantilla.Application.Features.Learning.Content.GetContent.Queries;
using Asisya.Plantilla.Domain.Dto.Learning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Asisya.Plantilla.Api.Controllers
{
    [ApiController]
    [Route("v1/learning")]
    public class LearningContentController : ControllerBase
    {
        private readonly IMediator _mediator;

        public LearningContentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("content")]
        [Authorize]
        public async Task<ActionResult<CourseContentResult>> GetContent()
        {
            long? studentId = null;

            if (User.IsInRole("Student") &&
                long.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var sid))
            {
                studentId = sid;
            }

            var result = await _mediator.Send(new GetContentQuery { StudentId = studentId });
            return Ok(result);
        }

        [HttpPost("admin/content/exercises")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ExerciseContentResult>> AddExercise([FromBody] AddExerciseCommand command)
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetContent), result);
        }

        [HttpPut("admin/content/exercises/{slugId}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ExerciseContentResult>> UpdateExercise(string slugId, [FromBody] UpdateExerciseCommand command)
        {
            command.SlugId = slugId;
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("admin/content/exercises/{slugId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteExercise(string slugId)
        {
            await _mediator.Send(new DeleteExerciseCommand { SlugId = slugId });
            return NoContent();
        }

        [HttpPost("admin/content/lessons")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<LessonContentResult>> AddLesson([FromBody] AddLessonCommand command)
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetContent), result);
        }

        [HttpPut("admin/content/lessons/{slugId}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<LessonContentResult>> UpdateLesson(string slugId, [FromBody] UpdateLessonCommand command)
        {
            command.SlugId = slugId;
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("admin/content/lessons/{slugId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteLesson(string slugId)
        {
            await _mediator.Send(new DeleteLessonCommand { SlugId = slugId });
            return NoContent();
        }
    }
}
