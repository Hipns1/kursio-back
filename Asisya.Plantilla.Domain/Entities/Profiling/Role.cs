using Asisya.Plantilla.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Domain.Entities.Profiling
{
    [Table("Role", Schema = "prof")]
    public class Role : BaseEntity
    {
        public string Name { get; set; }
        public virtual List<RoleModule> RoleModulesList { get; set; } = new List<RoleModule>();
    }
}
