using Asisya.Plantilla.Domain.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace Asisya.Plantilla.Domain.Entities.Learning
{
    [Table("StudentRoadmap", Schema = "learning")]
    public class StudentRoadmap : BaseEntity
    {
        public long StudentId { get; set; }
        public string ProfileSummary { get; set; }
        public string RoadmapJson { get; set; }
        public string AnswersJson { get; set; }
        public int EstimatedWeeks { get; set; }

        public virtual Student Student { get; set; }
    }
}
