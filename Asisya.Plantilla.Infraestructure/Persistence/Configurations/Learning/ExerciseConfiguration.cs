using Asisya.Plantilla.Domain.Entities.Learning;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Asisya.Plantilla.Infraestructure.Persistence.Configurations.Learning
{
    public class ExerciseConfiguration : IEntityTypeConfiguration<Exercise>
    {
        public void Configure(EntityTypeBuilder<Exercise> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.SlugId).IsRequired().HasMaxLength(20);
            builder.Property(e => e.ExerciseType).IsRequired().HasMaxLength(30);
            builder.Property(e => e.Question).IsRequired();
            builder.Property(e => e.Explanation).IsRequired();
            builder.Property(e => e.OptionsJson).HasColumnType("jsonb");
            builder.Property(e => e.KeywordsJson).HasColumnType("jsonb");
            builder.Property(e => e.BlanksJson).HasColumnType("jsonb");
            builder.HasIndex(e => e.SlugId).IsUnique();
        }
    }
}
