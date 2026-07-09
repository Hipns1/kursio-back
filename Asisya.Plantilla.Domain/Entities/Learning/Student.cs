using Asisya.Plantilla.Domain.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace Asisya.Plantilla.Domain.Entities.Learning
{
    [Table("Student", Schema = "learning")]
    public class Student : BaseEntity
    {
        public string Name { get; set; }
        public string DocumentNumber { get; set; }
        public string AccessKey { get; set; }
        public bool IsActive { get; set; } = true;

        public virtual StudentProgress Progress { get; set; }
        public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
    }
}
