using Asisya.Plantilla.Domain.Entities.Learning;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Asisya.Plantilla.Infraestructure.Persistence.Configurations.Learning
{
    public class StudentProgressConfiguration : IEntityTypeConfiguration<StudentProgress>
    {
        public void Configure(EntityTypeBuilder<StudentProgress> builder)
        {
            builder.HasKey(p => p.Id);
            builder.Property(p => p.ProgressData)
                .IsRequired()
                .HasColumnType("jsonb")
                .HasDefaultValue("{}");
        }
    }
}
