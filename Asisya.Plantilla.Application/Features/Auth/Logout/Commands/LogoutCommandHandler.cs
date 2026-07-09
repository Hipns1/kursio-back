using Asisya.Plantilla.Domain.Entities.Audit;
using Asisya.Plantilla.Infraestructure.Interfaces.Audit;
using Asisya.Plantilla.Infraestructure.Interfaces.Auth;
using Asisya.Plantilla.Infraestructure.Interfaces.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Application.Features.Auth.Logout.Commands
{
    public class LogoutCommandHandler : IRequestHandler<LogoutCommand, bool>
    {
        private readonly ITokenCacheService _tokenCacheService;

        public LogoutCommandHandler(ITokenCacheService tokenCacheService)
        {
            _tokenCacheService = tokenCacheService;
        }

        public async Task<bool> Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
                return false;

            var username = await _tokenCacheService.GetUsernameByRefreshTokenAsync(request.RefreshToken);

            if (string.IsNullOrEmpty(username))
                return true;

            await _tokenCacheService.RevokeRefreshTokenAsync(username);

            return true;
        }
    }
}
