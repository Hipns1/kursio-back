using Asisya.Plantilla.Application.Features.Auth.Login.Commands;
using Asisya.Plantilla.Application.Features.Auth.Logout.Commands;
using Asisya.Plantilla.Application.Features.Auth.ResentOTP;
using Asisya.Plantilla.Application.Features.Auth.SesionAudit.Commands;
using Asisya.Plantilla.Domain.Dto.Auth;
using MediatR;
using Microsoft.AspNetCore.Mvc;


namespace Asisya.Plantilla.Api.Controllers
{
    [ApiController]
    [Route("v1/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResult>> Login([FromBody] LoginCommand command)
        {
            var result = await _mediator.Send(command);

            if (result == null)
            {
                return Unauthorized();
            }

            if (result.OtpRequired)
            {
                return Ok(result);
            }

            if (!string.IsNullOrEmpty(result.AccessToken))
            {
                return Ok(result);
            }

            return Unauthorized();
        }

        [HttpPost("refresh")]
        public async Task<ActionResult<LoginResult>> Refresh([FromBody] RefreshTokenCommand command)
        {
            var result = await _mediator.Send(command);

            if (result == null || string.IsNullOrEmpty(result.AccessToken))
            {
                return Unauthorized("Refresh token is invalid or expired. Please log in again.");
            }

            return Ok(result);
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] LogoutCommand command)
        {
            if (string.IsNullOrWhiteSpace(command.RefreshToken))
            {
                return BadRequest("Refresh Token is required for logout.");
            }

            var success = await _mediator.Send(command);

            return NoContent();
        }

        [HttpPost("resend-otp")]
        public async Task<ActionResult<bool>> ResendOtp([FromBody] ResendOtpCommand command)
        {
            var success = await _mediator.Send(command);

            if (success)
            {
                return Ok(true);
            }
            else
            {
                return BadRequest(false);
            }
        }
    }

}