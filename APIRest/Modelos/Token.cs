using System;

namespace APIRest.Modelos
{
    public class Token
    {
        public string BearerToken { get; set; }

        public DateTime FechaExpiracion { get; set; }
    }


    public class PrmEntradaToken
    {
        public string Correo { get; set; }

        public string Contraseña { get; set; }
    }
}
