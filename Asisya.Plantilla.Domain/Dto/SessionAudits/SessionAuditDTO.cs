using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Domain.Dto.SessionAudits
{
    public class SessionAuditDTO
    {
        public long Id { get; set; }
        public string Username { get; set; }
        public DateTime LoginDate { get; set; }
        public string IpAddress { get; set; }
        public string RefreshToken { get; set; }
        public DateTime RefreshTokenExpiryDate { get; set; }
        public bool IsRevoked { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
