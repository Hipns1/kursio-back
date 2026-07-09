using Asisya.Plantilla.Domain.Entities.Audit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Asisya.Plantilla.Infraestructure.Persistence.Configurations.Audit
{
    public class SessionAuditConfiguration : IEntityTypeConfiguration<SessionAudit>
    {
        public void Configure(EntityTypeBuilder<SessionAudit> builder)
        {
            builder.HasKey(sa => sa.Id);
        }
    }
}
