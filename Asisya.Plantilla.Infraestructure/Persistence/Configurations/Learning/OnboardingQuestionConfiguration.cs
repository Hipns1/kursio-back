using Asisya.Plantilla.Domain.Entities.Learning;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Asisya.Plantilla.Infraestructure.Persistence.Configurations.Learning
{
    public class OnboardingQuestionConfiguration : IEntityTypeConfiguration<OnboardingQuestion>
    {
        public void Configure(EntityTypeBuilder<OnboardingQuestion> builder)
        {
            builder.HasKey(q => q.Id);
            builder.Property(q => q.Text).IsRequired();
            builder.Property(q => q.IsActive).HasDefaultValue(true);
            builder.Property(q => q.IsDefault).HasDefaultValue(false);

            builder.HasMany(q => q.Options)
                .WithOne(o => o.Question)
                .HasForeignKey(o => o.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
