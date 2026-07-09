using Asisya.Plantilla.Application.Features.Learning.Onboarding.GetQuestions.Queries;
using Asisya.Plantilla.Application.Features.Learning.Onboarding.GetRoadmap.Queries;
using Asisya.Plantilla.Application.Features.Learning.Onboarding.Submit.Commands;
using Asisya.Plantilla.Domain.Dto.Learning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Asisya.Plantilla.Api.Controllers
{
    [ApiController]
    [Route("v1/learning/onboarding")]
    [Authorize(Roles = "Student")]
    public class LearningOnboardingController : ControllerBase
    {
        private readonly IMediator _mediator;

        public LearningOnboardingController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("questions")]
        public async Task<ActionResult<List<OnboardingQuestionResult>>> GetQuestions()
        {
            var result = await _mediator.Send(new GetOnboardingQuestionsQuery());
            return Ok(result);
        }

        [HttpPost("submit")]
        public async Task<ActionResult<StudentRoadmapResult>> Submit([FromBody] SubmitOnboardingRequest request)
        {
            var studentId = GetStudentId();
            if (studentId == null) return Unauthorized();

            var command = new SubmitOnboardingCommand
            {
                StudentId = studentId.Value,
                Answers = request.Answers
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpGet("roadmap")]
        public async Task<ActionResult<StudentRoadmapResult>> GetRoadmap()
        {
            var studentId = GetStudentId();
            if (studentId == null) return Unauthorized();

            var result = await _mediator.Send(new GetStudentRoadmapQuery { StudentId = studentId.Value });
            if (result == null) return NotFound();
            return Ok(result);
        }

        private long? GetStudentId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst("studentId")?.Value;
            return long.TryParse(claim, out var id) ? id : null;
        }
    }
}
