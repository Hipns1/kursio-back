using Asisya.Plantilla.Application.Features.Learning.Admin.CreateStudent.Commands;
using Asisya.Plantilla.Application.Features.Learning.Admin.DeleteStudent.Commands;
using Asisya.Plantilla.Application.Features.Learning.Admin.GetStudents.Queries;
using Asisya.Plantilla.Application.Features.Learning.Admin.ResetStudentProgress.Commands;
using Asisya.Plantilla.Application.Features.Learning.Admin.ToggleStudentActive.Commands;
using Asisya.Plantilla.Application.Features.Learning.Admin.UpdateStudent.Commands;
using Asisya.Plantilla.Application.Features.Learning.Content.Admin.CreateCourse.Commands;
using Asisya.Plantilla.Application.Features.Learning.Content.Admin.CreatePhase.Commands;
using Asisya.Plantilla.Application.Features.Learning.Content.Admin.DeleteCourse.Commands;
using Asisya.Plantilla.Application.Features.Learning.Content.Admin.DeletePhase.Commands;
using Asisya.Plantilla.Application.Features.Learning.Content.Admin.UpdateCourse.Commands;
using Asisya.Plantilla.Application.Features.Learning.Content.Admin.UpdatePhase.Commands;
using Asisya.Plantilla.Application.Features.Learning.Content.GetCourses.Queries;
using Asisya.Plantilla.Application.Features.Learning.Onboarding.Admin.CreateQuestion.Commands;
using Asisya.Plantilla.Application.Features.Learning.Onboarding.Admin.DeleteQuestion.Commands;
using Asisya.Plantilla.Application.Features.Learning.Onboarding.Admin.GetAllQuestions.Queries;
using Asisya.Plantilla.Application.Features.Learning.Onboarding.Admin.UpdateQuestion.Commands;
using Asisya.Plantilla.Domain.Dto.Learning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Asisya.Plantilla.Api.Controllers
{
    [ApiController]
    [Route("v1/learning/admin")]
    [Authorize(Roles = "Admin")]
    public class LearningAdminController : ControllerBase
    {
        private readonly IMediator _mediator;

        public LearningAdminController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // ── Courses ────────────────────────────────────────────────────────────

        [HttpGet("courses")]
        public async Task<ActionResult<List<CourseSummaryResult>>> GetCourses()
        {
            var result = await _mediator.Send(new GetCoursesQuery());
            return Ok(result);
        }

        [HttpPost("courses")]
        public async Task<ActionResult<CourseSummaryResult>> CreateCourse([FromBody] CreateCourseCommand command)
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetCourses), result);
        }

        [HttpPut("courses/{id}")]
        public async Task<ActionResult<CourseSummaryResult>> UpdateCourse(long id, [FromBody] UpdateCourseCommand command)
        {
            command.Id = id;
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("courses/{id}")]
        public async Task<IActionResult> DeleteCourse(long id)
        {
            await _mediator.Send(new DeleteCourseCommand { Id = id });
            return NoContent();
        }

        // ── Phases ─────────────────────────────────────────────────────────────

        [HttpPost("phases")]
        public async Task<ActionResult<PhaseContentResult>> CreatePhase([FromBody] CreatePhaseCommand command)
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetCourses), result);
        }

        [HttpPut("phases/{id}")]
        public async Task<ActionResult> UpdatePhase(long id, [FromBody] UpdatePhaseCommand command)
        {
            command.Id = id;
            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("phases/{id}")]
        public async Task<IActionResult> DeletePhase(long id)
        {
            await _mediator.Send(new DeletePhaseCommand { Id = id });
            return NoContent();
        }

        // ── Students ───────────────────────────────────────────────────────────

        [HttpGet("students")]
        public async Task<ActionResult<List<StudentSummaryResult>>> GetStudents()
        {
            var result = await _mediator.Send(new GetStudentsQuery());
            return Ok(result);
        }

        [HttpPost("students")]
        public async Task<ActionResult<CreateStudentResult>> CreateStudent([FromBody] CreateStudentCommand command)
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetStudents), result);
        }

        [HttpPut("students/{id}")]
        public async Task<ActionResult<StudentSummaryResult>> UpdateStudent(long id, [FromBody] UpdateStudentCommand command)
        {
            command.Id = id;
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("students/{id}")]
        public async Task<IActionResult> DeleteStudent(long id)
        {
            await _mediator.Send(new DeleteStudentCommand { Id = id });
            return NoContent();
        }

        [HttpPatch("students/{id}/toggle")]
        public async Task<ActionResult<StudentSummaryResult>> ToggleStudentActive(long id)
        {
            var result = await _mediator.Send(new ToggleStudentActiveCommand { Id = id });
            return Ok(result);
        }

        [HttpPost("students/{id}/reset-progress")]
        public async Task<IActionResult> ResetStudentProgress(long id)
        {
            await _mediator.Send(new ResetStudentProgressCommand { StudentId = id });
            return NoContent();
        }

        [HttpGet("students/{id}/progress")]
        public async Task<ActionResult> GetStudentProgress(long id)
        {
            var students = await _mediator.Send(new GetStudentsQuery());
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null) return NotFound();
            return Ok(new { exercises = Array.Empty<object>(), lessonsRead = Array.Empty<string>() });
        }

        // ── Onboarding Questions ────────────────────────────────────────────────

        [HttpGet("onboarding/questions")]
        public async Task<ActionResult<List<OnboardingQuestionResult>>> GetOnboardingQuestions()
        {
            var result = await _mediator.Send(new GetAllOnboardingQuestionsQuery());
            return Ok(result);
        }

        [HttpPost("onboarding/questions")]
        public async Task<ActionResult<OnboardingQuestionResult>> CreateOnboardingQuestion([FromBody] CreateOnboardingQuestionCommand command)
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetOnboardingQuestions), result);
        }

        [HttpPut("onboarding/questions/{id}")]
        public async Task<ActionResult<OnboardingQuestionResult>> UpdateOnboardingQuestion(long id, [FromBody] UpdateOnboardingQuestionCommand command)
        {
            command.Id = id;
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("onboarding/questions/{id}")]
        public async Task<IActionResult> DeleteOnboardingQuestion(long id)
        {
            await _mediator.Send(new DeleteOnboardingQuestionCommand { Id = id });
            return NoContent();
        }
    }
}
