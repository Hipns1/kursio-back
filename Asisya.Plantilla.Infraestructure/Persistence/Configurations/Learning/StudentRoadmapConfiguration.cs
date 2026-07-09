using Asisya.Plantilla.Domain.Entities.Learning;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Asisya.Plantilla.Infraestructure.Persistence.Configurations.Learning
{
    public class StudentRoadmapConfiguration : IEntityTypeConfiguration<StudentRoadmap>
    {
        public void Configure(EntityTypeBuilder<StudentRoadmap> builder)
        {
            builder.HasKey(r => r.Id);
            builder.Property(r => r.ProfileSummary).IsRequired();
            builder.Property(r => r.RoadmapJson).IsRequired();
            builder.Property(r => r.AnswersJson).IsRequired();

            builder.HasOne(r => r.Student)
                .WithOne()
                .HasForeignKey<StudentRoadmap>(r => r.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(r => r.StudentId).IsUnique();
        }
    }
}
