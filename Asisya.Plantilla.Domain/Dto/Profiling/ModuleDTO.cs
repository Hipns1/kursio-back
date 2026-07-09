using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Domain.Dto.Profiling
{
    public class ModuleDTO
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public string Icon { get; set; }
        public string Component { get; set; }
        public bool IsExcludeNav { get; set; }
        public int Level { get; set; }
    }
}
