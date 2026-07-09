using Asisya.Plantilla.Domain.Dto.Masivapp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Infraestructure.Interfaces.ExternalService
{
    public interface IMasivappEmailSenderService
    {
        Task<bool> SendEmailAsync(EmailSendRequest request);
    }
}
