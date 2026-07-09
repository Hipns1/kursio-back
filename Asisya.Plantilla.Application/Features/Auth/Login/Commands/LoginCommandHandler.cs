using Asisya.Plantilla.Domain.Dto.Auth;
using Asisya.Plantilla.Domain.Entities.Audit;
using Asisya.Plantilla.Infraestructure.Interfaces.Auth;
using Asisya.Plantilla.Infraestructure.Interfaces.Common;
using Asisya.Plantilla.Infraestructure.Interfaces.ExternalService;
using Asisya.Plantilla.Infraestructure.Interfaces.Profiling;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Asisya.Plantilla.Application.Features.Auth.Login.Commands
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResult>
    {
        private readonly IAuthLADPService _authLADPService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        private readonly IRoleQueryRepository _roleQueryRepository;
        private readonly ITokenCacheService _tokenCacheService;

        public LoginCommandHandler(
            IAuthLADPService authLADPService,
            IUnitOfWork unitOfWork,
            IConfiguration configuration,
            IRoleQueryRepository roleQueryRepository,
            ITokenCacheService tokenCacheService)
        {
            _authLADPService = authLADPService;
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            _roleQueryRepository = roleQueryRepository;
            _tokenCacheService = tokenCacheService;
        }

        public async Task<LoginResult> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var loginDto = new LoginDTO { Username = request.Username, Password = request.Password };

            var apiResponse = await _authLADPService.ValidateUserAsync(loginDto, request.Otp);

            var result = new LoginResult
            {
                AccessToken = null,
                RefreshToken = null,
                User = null
            };

            const int OtpRequiredCode = 1;

            if (apiResponse.Mensaje.CodigoMensaje == OtpRequiredCode)
            {
                result.OtpRequired = true;
                return result;
            }

            if (apiResponse.Mensaje.CodigoMensaje == 999)
            {
                result.OtpRequired = true;
                await _authLADPService.ResendOtpAsync(loginDto);
            }

            if (apiResponse.Mensaje.CodigoMensaje == 0)
            {
                var fullName = apiResponse.Roles?.FirstOrDefault()?.Descripcion ?? request.Username;

                var roleDescriptions = apiResponse.Roles?
                                                     .Skip(1)
                                                     .Select(r => r.Descripcion)
                                                     .ToList() ?? new List<string>();

                var dbRoles = await _roleQueryRepository.GetRolesByNamesAsync(roleDescriptions);

                var tokenHandler = new JwtSecurityTokenHandler();
                var jwtSettings = _configuration.GetSection("JwtSettings");
                var key = Encoding.ASCII.GetBytes(jwtSettings["Secret"]);

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, request.Username),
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

                var token = tokenHandler.CreateToken(tokenDescriptor);
                var accessToken = tokenHandler.WriteToken(token);

                var refreshToken = GenerateRefreshToken();
                var refreshTokenExpiry = TimeSpan.FromHours(refreshTokenExpiryHours);

                await _tokenCacheService.StoreRefreshTokenAsync(
                    request.Username,
                    refreshToken,
                    refreshTokenExpiry
                );

                var sessionAudit = new SessionAudit
                {
                    Username = request.Username,
                    LoginDate = DateTime.UtcNow
                };
                await _unitOfWork.Repository<SessionAudit>().AddAsync(sessionAudit);

                result.AccessToken = accessToken;
                result.RefreshToken = refreshToken;
                result.User = new UserResult
                {
                    Username = request.Username,
                    Name = fullName,
                    Roles = dbRoles.ToList()
                };
            }

            await _unitOfWork.CompleteAsync();

            return result;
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
    }
}