using Asisya.Plantilla.Domain.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace Asisya.Plantilla.Domain.Entities.Learning
{
    [Table("Exercise", Schema = "learning")]
    public class Exercise : BaseEntity
    {
        public string SlugId { get; set; }
        public long PhaseId { get; set; }
        public string ExerciseType { get; set; }
        public string Question { get; set; }
        public string? Code { get; set; }
        public string? OptionsJson { get; set; }
        public int? CorrectIndex { get; set; }
        public string? KeywordsJson { get; set; }
        public string? BlanksJson { get; set; }
        public string Explanation { get; set; }
        public int Order { get; set; }
        public bool IsDefault { get; set; } = false;

        public virtual Phase Phase { get; set; }
    }
}
