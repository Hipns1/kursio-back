using Asisya.Plantilla.Domain.Entities.Learning;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Asisya.Plantilla.Infraestructure.Persistence.Configurations.Learning
{
    public class LessonConfiguration : IEntityTypeConfiguration<Lesson>
    {
        public void Configure(EntityTypeBuilder<Lesson> builder)
        {
            builder.HasKey(l => l.Id);
            builder.Property(l => l.SlugId).IsRequired().HasMaxLength(20);
            builder.Property(l => l.Title).IsRequired().HasMaxLength(300);
            builder.Property(l => l.BlocksJson).IsRequired().HasColumnType("jsonb");
            builder.HasIndex(l => l.SlugId).IsUnique();
        }
    }
}
