using Aplicacion.ModeloService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.InterfaceService
{
    public interface ITokenService
    {
        RespuestaToken GenerarToken(string email);
    }
}
