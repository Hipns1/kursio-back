using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Domain.Dto.Masivapp
{
    public class Recipient
    {
        public string Email { get; set; }
        public string? Name { get; set; }
        public Dictionary<string, object>? Params { get; set; }
    }
}
