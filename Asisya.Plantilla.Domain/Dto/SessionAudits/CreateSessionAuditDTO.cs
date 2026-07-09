using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Domain.Dto.SessionAudits
{
    public class CreateSessionAuditDTO
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public DateTime LoginDate { get; set; }
        public DateTime? LogoutDate { get; set; }
        public string IpAddress { get; set; }
    }
}
