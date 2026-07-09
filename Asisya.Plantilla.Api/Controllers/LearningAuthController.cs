using Asisya.Plantilla.Application.Features.Learning.Admin.Login.Commands;
using Asisya.Plantilla.Application.Features.Learning.Student.Login.Commands;
using Asisya.Plantilla.Domain.Dto.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Asisya.Plantilla.Api.Controllers
{
    [ApiController]
    [Route("v1/learning/auth")]
    public class LearningAuthController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IStudentRepository _studentRepository;

        public LearningAuthController(IMediator mediator, IStudentRepository studentRepository)
        {
            _mediator = mediator;
            _studentRepository = studentRepository;
        }

        [HttpPost("admin/login")]
        public async Task<ActionResult<AdminLoginResult>> AdminLogin([FromBody] AdminLoginCommand command)
        {
            var result = await _mediator.Send(command);
            if (result is null) return Unauthorized("Credenciales inválidas.");
            return Ok(result);
        }

        [HttpPost("student/login")]
        public async Task<ActionResult<StudentLoginResult>> StudentLogin([FromBody] StudentLoginCommand command)
        {
            try
            {
                var result = await _mediator.Send(command);
                if (result is null) return Unauthorized("Llave de acceso inválida.");
                return Ok(result);
            }
            catch (InvalidOperationException ex) when (ex.Message == "ACCOUNT_INACTIVE")
            {
                return StatusCode(403, "Tu cuenta está desactivada. Contactá al administrador.");
            }
        }

        [HttpGet("student/validate")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> ValidateStudentSession()
        {
            var studentIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(studentIdClaim, out var studentId))
                return Unauthorized("Token inválido.");

            var student = await _studentRepository.GetByIdAsync(studentId);
            if (student is null)
                return Unauthorized("Cuenta no encontrada.");
            if (!student.IsActive)
                return StatusCode(403, "Tu cuenta está desactivada.");

            var allowedCourseIds = student.StudentCourses.Select(sc => sc.CourseId).ToList();
            return Ok(new { isActive = true, allowedCourseIds });
        }
    }
}
