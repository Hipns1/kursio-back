using Asisya.Plantilla.Domain.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace Asisya.Plantilla.Domain.Entities.Learning
{
    [Table("OnboardingQuestion", Schema = "learning")]
    public class OnboardingQuestion : BaseEntity
    {
        public string Text { get; set; }
        public int Order { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDefault { get; set; } = false;

        public virtual ICollection<OnboardingOption> Options { get; set; } = new List<OnboardingOption>();
    }
}
