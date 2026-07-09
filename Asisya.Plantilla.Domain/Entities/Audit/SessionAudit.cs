using Asisya.Plantilla.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Domain.Entities.Audit
{
    [Table("SessionAudits", Schema = "auth")]
    public class SessionAudit : BaseEntity
    {
        public string? Username { get; set; }
        public DateTime LoginDate { get; set; }
    }
}
