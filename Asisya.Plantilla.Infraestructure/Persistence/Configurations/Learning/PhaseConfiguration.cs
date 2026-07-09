using Asisya.Plantilla.Domain.Entities.Learning;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Asisya.Plantilla.Infraestructure.Persistence.Configurations.Learning
{
    public class PhaseConfiguration : IEntityTypeConfiguration<Phase>
    {
        public void Configure(EntityTypeBuilder<Phase> builder)
        {
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
            builder.Property(p => p.Icon).IsRequired().HasMaxLength(10);
            builder.HasIndex(p => new { p.CourseId, p.Order }).IsUnique();

            builder.HasMany(p => p.Lessons)
                .WithOne(l => l.Phase)
                .HasForeignKey(l => l.PhaseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(p => p.Exercises)
                .WithOne(e => e.Phase)
                .HasForeignKey(e => e.PhaseId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
