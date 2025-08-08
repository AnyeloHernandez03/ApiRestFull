using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.ModeloService
{
    public class JwtSettings
    {
        public string LlaveJwt { get; set; } = string.Empty;
        public int ExpiracionHorasToken { get; set; }
    }
}
