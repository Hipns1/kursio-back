using Asisya.Plantilla.Domain.Dto.SessionAudits;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Infraestructure.Interfaces.Audit
{
    public interface ISessionAuditQueryRepository
    {
        Task<SessionAuditDTO> GetSessionAuditById(long id);
        Task<IReadOnlyList<SessionAuditDTO>> GetAllSessionAudit();
    }
}
