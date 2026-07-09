using Asisya.Plantilla.Domain.Common;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Domain.Entities.Profiling
{
    [Table("Module", Schema = "prof")]
    public class Module : BaseEntity
    {
        public string Name { get; set; }
        public string Path { get; set; }
        public string Icon { get; set; }
        public string Component { get; set; }
        public bool IsExcludeNav { get; set; }
        public int Level { get; set; }

        public virtual List<RoleModule> RoleModulesList { get; set; } = new List<RoleModule>();
    }
}
