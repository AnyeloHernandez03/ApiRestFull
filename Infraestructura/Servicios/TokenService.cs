using Aplicacion.ModeloService;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Aplicacion.InterfaceService;
namespace Infraestructura.Servicios
{
    public class TokenService : ITokenService
    {
        private readonly JwtSettings _jwtSettings;

        public TokenService(IOptions<JwtSettings> Jwtoptions)
        {
            _jwtSettings = Jwtoptions?.Value ?? throw new ArgumentNullException(nameof(Jwtoptions));
        }

        public RespuestaToken GenerarToken(string email)
        {
            try
            {
                var claims = new List<Claim>
                {
                    new Claim("Email", email)
                };
                var llave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.LlaveJwt));
                var creds = new SigningCredentials(llave, SecurityAlgorithms.HmacSha256);
                var expiracion = DateTime.Now.AddHours(Convert.ToInt32(_jwtSettings.ExpiracionHorasToken));
                var token = new JwtSecurityToken(
                    issuer: null,
                    audience: null,
                    claims: claims,
                    expires: expiracion,
                    signingCredentials: creds
                );

                return new RespuestaToken
                {
                    Token = new JwtSecurityTokenHandler().WriteToken(token),
                    Expiracion = expiracion
                };
            }
            catch (Exception ex)
            {
                return new RespuestaToken();
            }
        }


    }
}
