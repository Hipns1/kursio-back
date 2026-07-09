using Asisya.Plantilla.Domain.Dto.SessionAudits;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Application.Features.Audit.SessionAudits.Queries
{
    public class GetSessionAuditQuery : IRequest<SessionAuditDTO>
    {
        public long Id { get; set; }
    }
}
