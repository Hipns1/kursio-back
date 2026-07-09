using Asisya.Plantilla.Domain.Dto.Auth;
using Asisya.Plantilla.Domain.Entities.Audit;
using Asisya.Plantilla.Infraestructure.Interfaces.Audit;
using Asisya.Plantilla.Infraestructure.Interfaces.Auth;
using Asisya.Plantilla.Infraestructure.Interfaces.Common;
using Asisya.Plantilla.Infraestructure.Interfaces.Profiling;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Asisya.Plantilla.Application.Features.Auth.SesionAudit.Commands
{
    public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, LoginResult>
    {
        private readonly IConfiguration _configuration;
        private readonly IRoleQueryRepository _roleQueryRepository;
        private readonly ITokenCacheService _tokenCacheService;

        public RefreshTokenCommandHandler(
            IConfiguration configuration,
            IRoleQueryRepository roleQueryRepository,
            ITokenCacheService tokenCacheService)
        {
            _configuration = configuration;
            _roleQueryRepository = roleQueryRepository;
            _tokenCacheService = tokenCacheService;
        }

        public async Task<LoginResult> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            var result = new LoginResult { AccessToken = null, RefreshToken = null, User = null };

            var principal = GetPrincipalFromExpiredToken(request.AccessToken);
            if (principal == null) return result;

            var usernameClaim = principal.FindFirst(ClaimTypes.Name)?.Value;
            var fullNameClaim = principal.FindFirst("fullname")?.Value;
            var roleNamesFromToken = principal.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

            if (string.IsNullOrWhiteSpace(usernameClaim) || !roleNamesFromToken.Any())
                return result;

            if (string.IsNullOrWhiteSpace(request.RefreshToken))
                return result;

            var isValidToken = await _tokenCacheService.ValidateRefreshTokenAsync(
                usernameClaim,
                request.RefreshToken);

            if (!isValidToken)
                return result;

            var username = usernameClaim;
            var fullName = fullNameClaim ?? username;

            var dbRoles = await _roleQueryRepository.GetRolesByNamesAsync(roleNamesFromToken);

            var tokenHandler = new JwtSecurityTokenHandler();
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var key = Encoding.ASCII.GetBytes(jwtSettings["Secret"]);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, username),
                new Claim("fullname", fullName),
            };
            claims.AddRange(dbRoles.Select(r => new Claim(ClaimTypes.Role, r.Name)));

            var accessTokenExpiryMinutes = jwtSettings.GetValue<int>("AccessTokenExpiryMinutes");
            var refreshTokenExpiryHours = jwtSettings.GetValue<int>("RefreshTokenExpiryHours");

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(accessTokenExpiryMinutes),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                )
            };

            var newToken = tokenHandler.CreateToken(tokenDescriptor);
            var newAccessToken = tokenHandler.WriteToken(newToken);

            var newRefreshToken = GenerateRefreshToken();
            var newExpiry = TimeSpan.FromHours(refreshTokenExpiryHours);

            await _tokenCacheService.RevokeRefreshTokenAsync(username);

            await _tokenCacheService.StoreRefreshTokenAsync(
                username,
                newRefreshToken,
                newExpiry
            );

            return new LoginResult
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                User = new UserResult
                {
                    Username = username,
                    Name = fullName,
                    Roles = dbRoles.ToList()
                }
            };
        }

        private string GenerateRefreshToken()
        {
            using (var rng = RandomNumberGenerator.Create())
            {
                var tokenBytes = new byte[32];
                rng.GetBytes(tokenBytes);
                return Convert.ToBase64String(tokenBytes);
            }
        }

        private ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
        {
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateLifetime = false,
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.ASCII.GetBytes(_configuration.GetSection("JwtSettings")["Secret"]))
            };

            var tokenHandler = new JwtSecurityTokenHandler();

            var principal = tokenHandler.ValidateToken(
                token,
                tokenValidationParameters,
                out SecurityToken securityToken);

            if (securityToken is JwtSecurityToken jwtSecurityToken &&
                jwtSecurityToken.Header.Alg.Equals(
                    SecurityAlgorithms.HmacSha256,
                    StringComparison.InvariantCultureIgnoreCase))
            {
                return principal;
            }

            return null;
        }
    }
}