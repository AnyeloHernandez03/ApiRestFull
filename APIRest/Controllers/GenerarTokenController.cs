using APIRest.Modelos;
using Aplicacion.InterfaceService;
using Aplicacion.ModeloService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIRest.Controllers
{
    
    [ApiController]
    [Route("Api")]

    public class GenerarTokenController: ControllerBase
    {
        private readonly ITokenService tokenService;

        public GenerarTokenController(ITokenService tokenService)
        {
            this.tokenService = tokenService;
        }


        [Authorize(AuthenticationSchemes = "BasicAuthentication")]
        [HttpGet("Token")]
        public async Task<ActionResult<RespuestaToken>> CrearToken()
        {
            try
            {
                var username = User.Identity?.Name;
                RespuestaToken respuestaToken =  tokenService.GenerarToken(username.ToString());
                return respuestaToken;
            }
            catch (Exception ex)

            {
                throw;
            }
            
        }
    }
}
