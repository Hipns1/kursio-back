using Asisya.Plantilla.Domain.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace Asisya.Plantilla.Domain.Entities.Learning
{
    [Table("OnboardingOption", Schema = "learning")]
    public class OnboardingOption : BaseEntity
    {
        public long QuestionId { get; set; }
        public string Text { get; set; }
        public int Order { get; set; }

        public virtual OnboardingQuestion Question { get; set; }
    }
}
