using Asisya.Plantilla.Application.Features.Profiling.RoleModules.Commands;
using Asisya.Plantilla.Application.Features.Profiling.RoleModules.Queries;
using Asisya.Plantilla.Domain.Dto.Profiling;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Asisya.Plantilla.Api.Controllers
{
    [Route("v1/[controller]")]
    [ApiController]
    public class RoleModulesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RoleModulesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<long>> CreateRoleModule([FromBody] CreateRoleModuleCommand command)
        {
            var roleModuleId = await _mediator.Send(command);

            return StatusCode(StatusCodes.Status201Created, roleModuleId);
        }

        [HttpGet("by-roles")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IReadOnlyList<ModuleDTO>>> GetModulesByRoleIds([FromQuery] List<long> roleIds)
        {
            var query = new GetModulesByRoleIdsQuery(roleIds);
            var modules = await _mediator.Send(query);

            return Ok(modules);
        }
    }
}
