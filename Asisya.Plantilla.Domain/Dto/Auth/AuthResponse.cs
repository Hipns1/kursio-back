using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Domain.Dto.Auth
{
    public class AuthResponse
    {
        public MessageDTO Mensaje { get; set; }
        public List<RoleDTO> Roles { get; set; }
        public string Token { get; set; }
    }
}
