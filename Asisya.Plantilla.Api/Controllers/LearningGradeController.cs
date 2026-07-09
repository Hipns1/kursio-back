using Asisya.Plantilla.Application.Features.Learning.Grade.Commands;
using Asisya.Plantilla.Domain.Dto.Learning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Asisya.Plantilla.Api.Controllers
{
    [ApiController]
    [Route("v1/learning/grade")]
    [Authorize(Roles = "Student")]
    public class LearningGradeController : ControllerBase
    {
        private readonly IMediator _mediator;

        public LearningGradeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult<GradeExerciseResult>> Grade([FromBody] GradeExerciseCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
