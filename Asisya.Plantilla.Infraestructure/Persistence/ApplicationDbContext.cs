using Asisya.Plantilla.Domain.Common;
using Asisya.Plantilla.Domain.Entities.Audit;
using Asisya.Plantilla.Domain.Entities.Learning;
using Asisya.Plantilla.Domain.Entities.Profiling;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Infraestructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        //Registrar aquí las entidades que hacen referencia a tablas
        #region Audit
        public DbSet<SessionAudit> SessionAudit { get; set; }
        #endregion

        #region Profiling
        public DbSet<Module> Modules { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<RoleModule> RoleModules { get; set; }
        #endregion

        #region Learning
        public DbSet<Course> Courses { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<StudentProgress> StudentProgress { get; set; }
        public DbSet<StudentCourse> StudentCourses { get; set; }
        public DbSet<Phase> Phases { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<Exercise> Exercises { get; set; }
        public DbSet<OnboardingQuestion> OnboardingQuestions { get; set; }
        public DbSet<OnboardingOption> OnboardingOptions { get; set; }
        public DbSet<StudentRoadmap> StudentRoadmaps { get; set; }
        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }


        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            OnBeforeSaving();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void OnBeforeSaving()
        {
            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedAt = DateTime.Now;
                        break;

                    case EntityState.Modified:
                        entry.Entity.UpdatedAt = DateTime.Now;
                        entry.Property("CreatedAt").IsModified = false;

                        break;
                }
            }
        }
    }
}
