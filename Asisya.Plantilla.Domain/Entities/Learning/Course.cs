using Asisya.Plantilla.Domain.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace Asisya.Plantilla.Domain.Entities.Learning
{
    [Table("Course", Schema = "learning")]
    public class Course : BaseEntity
    {
        public string Slug { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public string Color { get; set; }
        public int Order { get; set; }
        public bool IsDefault { get; set; } = false;
        public string[]? Prerequisites { get; set; }

        public virtual ICollection<Phase> Phases { get; set; } = new List<Phase>();
        public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
    }
}
