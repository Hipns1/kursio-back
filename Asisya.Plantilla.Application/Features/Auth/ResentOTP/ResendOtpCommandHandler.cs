using Asisya.Plantilla.Domain.Dto.Auth;
using Asisya.Plantilla.Infraestructure.Interfaces.ExternalService;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Application.Features.Auth.ResentOTP
{
    public class ResendOtpCommandHandler : IRequestHandler<ResendOtpCommand, bool>
    {
        private readonly IAuthLADPService _authLADPService;

        public ResendOtpCommandHandler(IAuthLADPService authLADPService)
        {
            _authLADPService = authLADPService;
        }

        public async Task<bool> Handle(ResendOtpCommand request, CancellationToken cancellationToken)
        {
            var loginDto = new LoginDTO
            {
                Username = request.Username,
                Password = request.Password
            };

            var apiResponse = await _authLADPService.ResendOtpAsync(loginDto);

            return apiResponse.Mensaje.CodigoMensaje == 1;
        }
    }
}
