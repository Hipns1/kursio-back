using Asisya.Plantilla.Domain.Entities.Profiling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Infraestructure.Persistence.Configurations.Profiling
{
    public class RoleModuleConfiguration : IEntityTypeConfiguration<RoleModule>
    {
        public void Configure(EntityTypeBuilder<RoleModule> builder)
        {
            builder.HasKey(rm => rm.Id);

            builder.HasOne(rm => rm.Role)
                .WithMany(r => r.RoleModulesList)
                .OnDelete(DeleteBehavior.NoAction)
                .HasForeignKey(rm => rm.RoleId);

            builder.HasOne(rm => rm.Module)
                .WithMany(m => m.RoleModulesList)
                .OnDelete(DeleteBehavior.NoAction)
                .HasForeignKey(rm => rm.ModuleId);
        }
    }
}
