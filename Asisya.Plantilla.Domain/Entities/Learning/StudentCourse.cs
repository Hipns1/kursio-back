using System.ComponentModel.DataAnnotations.Schema;

namespace Asisya.Plantilla.Domain.Entities.Learning
{
    [Table("StudentCourse", Schema = "learning")]
    public class StudentCourse
    {
        public long StudentId { get; set; }
        public long CourseId { get; set; }

        public virtual Student Student { get; set; }
        public virtual Course Course { get; set; }
    }
}
