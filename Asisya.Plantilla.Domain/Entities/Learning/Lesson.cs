using Asisya.Plantilla.Domain.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace Asisya.Plantilla.Domain.Entities.Learning
{
    [Table("Lesson", Schema = "learning")]
    public class Lesson : BaseEntity
    {
        public string SlugId { get; set; }
        public long PhaseId { get; set; }
        public string Title { get; set; }
        public string BlocksJson { get; set; }
        public int Order { get; set; }
        public bool IsDefault { get; set; } = false;

        public virtual Phase Phase { get; set; }
    }
}
