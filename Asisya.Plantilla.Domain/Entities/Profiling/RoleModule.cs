using Asisya.Plantilla.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Domain.Entities.Profiling
{
    [Table("RoleModule", Schema = "prof")]
    public class RoleModule : BaseEntity
    {
        public long RoleId { get; set; }
        public virtual Role Role { get; set; }
        public long ModuleId { get; set; }
        public virtual Module Module { get; set; }
    }
}
