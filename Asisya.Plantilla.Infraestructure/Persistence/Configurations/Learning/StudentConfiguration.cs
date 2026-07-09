using Asisya.Plantilla.Domain.Entities.Learning;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Asisya.Plantilla.Infraestructure.Persistence.Configurations.Learning
{
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Name).IsRequired().HasMaxLength(200);
            builder.Property(s => s.DocumentNumber).IsRequired().HasMaxLength(50);
            builder.Property(s => s.AccessKey).IsRequired().HasMaxLength(20);
            builder.HasIndex(s => s.AccessKey).IsUnique();

            builder.HasOne(s => s.Progress)
                .WithOne(p => p.Student)
                .HasForeignKey<StudentProgress>(p => p.StudentId);
        }
    }
}
