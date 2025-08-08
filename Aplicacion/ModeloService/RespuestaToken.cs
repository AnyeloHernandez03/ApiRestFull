using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.ModeloService
{
    public class RespuestaToken
    {
        public string? Token { get; set; }
        public DateTime Expiracion { get; set; }
    }

    public class RespuestaError
    {
        public string? error { get; set; }
        public string? mensaje { get; set; }
    }
}
