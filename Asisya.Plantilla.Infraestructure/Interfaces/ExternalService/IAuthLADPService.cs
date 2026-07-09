using Asisya.Plantilla.Domain.Dto.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Infraestructure.Interfaces.ExternalService
{
    public interface IAuthLADPService
    {
        Task<AuthResponse> ValidateUserAsync(LoginDTO user, string otp = null);
        Task<AuthResponse> ResendOtpAsync(LoginDTO user);
    }
}
