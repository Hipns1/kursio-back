using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Domain.Dto.Auth
{
    public class UserResult
    {
        public string Username { get; set; }
        public string Name { get; set; }
        public List<RoleResult> Roles { get; set; } = new List<RoleResult>();
    }
}
