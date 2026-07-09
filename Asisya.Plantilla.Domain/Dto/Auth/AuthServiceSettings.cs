using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Domain.Dto.Auth
{
    public class AuthServiceSettings
    {
        public string Endpoint { get; set; }
        public string Domain { get; set; }
        public string Signature { get; set; }
        public string ResendOtpEndpoint { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string AuthEndpoint { get; set; }
    }
}
