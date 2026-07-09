using Asisya.Plantilla.Domain.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace Asisya.Plantilla.Domain.Entities.Learning
{
    [Table("StudentProgress", Schema = "learning")]
    public class StudentProgress : BaseEntity
    {
        public long StudentId { get; set; }
        public string ProgressData { get; set; } = "{}";
        public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;
        public virtual Student Student { get; set; }
    }
}
