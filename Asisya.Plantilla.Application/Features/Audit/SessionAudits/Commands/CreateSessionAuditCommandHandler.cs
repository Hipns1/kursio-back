using Asisya.Plantilla.Domain.Entities.Audit;
using Asisya.Plantilla.Infraestructure.Interfaces.Common;
using MediatR;


namespace Asisya.Plantilla.Application.Features.Audit.SessionAudits.Commands
{
    public class CreateSessionAuditCommandHandler : IRequestHandler<CreateSessionAuditCommand, long>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateSessionAuditCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<long> Handle(CreateSessionAuditCommand request, CancellationToken cancellationToken)
        {
            var sessionAudit = new SessionAudit
            {
                Username = request.Username,
                LoginDate = DateTime.UtcNow,
            };

            await _unitOfWork.Repository<SessionAudit>().AddAsync(sessionAudit);

            await _unitOfWork.CompleteAsync();

            return sessionAudit.Id;
        }
    }
}
