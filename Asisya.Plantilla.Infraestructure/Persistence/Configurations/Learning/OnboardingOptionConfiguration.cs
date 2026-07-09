using Asisya.Plantilla.Domain.Entities.Learning;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Asisya.Plantilla.Infraestructure.Persistence.Configurations.Learning
{
    public class OnboardingOptionConfiguration : IEntityTypeConfiguration<OnboardingOption>
    {
        public void Configure(EntityTypeBuilder<OnboardingOption> builder)
        {
            builder.HasKey(o => o.Id);
            builder.Property(o => o.Text).IsRequired();
        }
    }
}
