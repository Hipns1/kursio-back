using Asisya.Plantilla.Domain.Dto.Learning;
using Asisya.Plantilla.Infraestructure.Interfaces.Learning;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Asisya.Plantilla.Application.Features.Learning.Student.Login.Commands
{
    public class StudentLoginCommandHandler : IRequestHandler<StudentLoginCommand, StudentLoginResult?>
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IStudentProgressRepository _progressRepository;
        private readonly IConfiguration _configuration;

        public StudentLoginCommandHandler(IStudentRepository studentRepository, IStudentProgressRepository progressRepository, IConfiguration configuration)
        {
            _studentRepository = studentRepository;
            _progressRepository = progressRepository;
            _configuration = configuration;
        }

        public async Task<StudentLoginResult?> Handle(StudentLoginCommand request, CancellationToken cancellationToken)
        {
            var student = await _studentRepository.GetByAccessKeyAsync(request.AccessKey.Trim().ToUpper());

            if (student is null)
                return null;

            if (!student.IsActive)
                throw new InvalidOperationException("ACCOUNT_INACTIVE");

            var jwtSection = _configuration.GetSection("JwtSettings");
            var key = Encoding.ASCII.GetBytes(jwtSection["Secret"]);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, student.Id.ToString()),
                new Claim(ClaimTypes.Name, student.Name),
                new Claim(ClaimTypes.Role, "Student"),
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(24),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var handler = new JwtSecurityTokenHandler();
            var token = handler.CreateToken(tokenDescriptor);

            await _progressRepository.TouchLastActivityAsync(student.Id);

            return new StudentLoginResult
            {
                AccessToken = handler.WriteToken(token),
                StudentId = student.Id,
                Name = student.Name,
                AllowedCourseIds = student.StudentCourses.Select(sc => sc.CourseId).ToList()
            };
        }
    }
}
