using Asisya.Plantilla.Domain.Entities.Learning;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json;

namespace Asisya.Plantilla.Infraestructure.Persistence.Configurations.Learning
{
    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Slug).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Name).IsRequired().HasMaxLength(200);
            builder.Property(c => c.Description).IsRequired().HasMaxLength(500);
            builder.Property(c => c.Icon).IsRequired().HasColumnType("text");
            builder.Property(c => c.Color).IsRequired().HasMaxLength(20);
            builder.Property(c => c.Prerequisites)
                .HasColumnType("text")
                .HasConversion(
                    v => v == null ? null : JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    v => v == null ? null : JsonSerializer.Deserialize<string[]>(v, (JsonSerializerOptions?)null));
            builder.HasIndex(c => c.Slug).IsUnique();
            builder.HasIndex(c => c.Order).IsUnique();

            builder.HasMany(c => c.Phases)
                .WithOne(p => p.Course)
                .HasForeignKey(p => p.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
