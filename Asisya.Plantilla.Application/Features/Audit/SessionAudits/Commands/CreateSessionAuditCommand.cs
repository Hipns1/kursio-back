using MediatR;

namespace Asisya.Plantilla.Application.Features.Audit.SessionAudits.Commands
{
    public class CreateSessionAuditCommand : IRequest<long>
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public DateTime LoginDate { get; set; }
        public DateTime? LogoutDate { get; set; }
        public string IpAddress { get; set; }
    }
}
