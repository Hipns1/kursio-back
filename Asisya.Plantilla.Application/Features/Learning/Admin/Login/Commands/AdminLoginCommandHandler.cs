using Asisya.Plantilla.Domain.Dto.Learning;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Asisya.Plantilla.Application.Features.Learning.Admin.Login.Commands
{
    public class AdminLoginCommandHandler : IRequestHandler<AdminLoginCommand, AdminLoginResult?>
    {
        private readonly IConfiguration _configuration;

        public AdminLoginCommandHandler(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public Task<AdminLoginResult?> Handle(AdminLoginCommand request, CancellationToken cancellationToken)
        {
            var adminSection = _configuration.GetSection("AdminSettings");
            var expectedUser = adminSection["Username"];
            var expectedPass = adminSection["Password"];

            if (request.Username != expectedUser || request.Password != expectedPass)
                return Task.FromResult<AdminLoginResult?>(null);

            var jwtSection = _configuration.GetSection("JwtSettings");
            var key = Encoding.ASCII.GetBytes(jwtSection["Secret"]);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, request.Username),
                new Claim(ClaimTypes.Role, "Admin"),
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(8),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var handler = new JwtSecurityTokenHandler();
            var token = handler.CreateToken(tokenDescriptor);

            return Task.FromResult<AdminLoginResult?>(new AdminLoginResult
            {
                AccessToken = handler.WriteToken(token)
            });
        }
    }
}
