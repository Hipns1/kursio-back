using Asisya.Plantilla.Domain.Dto.SessionAudits;
using Asisya.Plantilla.Infraestructure.Interfaces.Audit;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Application.Features.Audit.SessionAudits.Queries
{
    public class GetSessionAuditQueryHandler : IRequestHandler<GetSessionAuditQuery, SessionAuditDTO>
    {
        private readonly ISessionAuditQueryRepository _sessionAuditQueryRepository;

        public GetSessionAuditQueryHandler(ISessionAuditQueryRepository sessionAuditQueryRepository)
        {
            _sessionAuditQueryRepository = sessionAuditQueryRepository;
        }

        public async Task<SessionAuditDTO> Handle(GetSessionAuditQuery request, CancellationToken cancellationToken)
        {
            return await _sessionAuditQueryRepository.GetSessionAuditById(request.Id);
        }
    }
}
