using Aplicacion.ModeloService;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

public class BasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
#pragma warning disable CS0618 // ISystemClock está obsoleto pero aún es necesario

    private readonly IConfiguration _configuration;
    private string _authErrorMessage = "No autorizado"; // mensaje personalizado

    public BasicAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        ISystemClock clock,
        IConfiguration configuration)
        : base(options, logger, encoder, clock)
    {
        _configuration = configuration;
    }


    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.ContainsKey("Authorization"))
        {
            _authErrorMessage = "Falta encabezado Authorization";
            return Task.FromResult(AuthenticateResult.Fail(_authErrorMessage));
        }

        var header = AuthenticationHeaderValue.Parse(Request.Headers["Authorization"]);
        if (header.Scheme != "Basic")
        {
            _authErrorMessage = "Esquema de autenticación inválido";
            return Task.FromResult(AuthenticateResult.Fail(_authErrorMessage));
        }

        var credentialBytes = Convert.FromBase64String(header.Parameter ?? "");
        var credentials = Encoding.UTF8.GetString(credentialBytes).Split(':', 2);
        if (credentials.Length != 2)
        {
            _authErrorMessage = "Credenciales mal formateadas";
            return Task.FromResult(AuthenticateResult.Fail(_authErrorMessage));
        }

        var username = credentials[0];
        var password = credentials[1];

        if (username != _configuration["AutUss"] || password != _configuration["AutPss"])
        {
            _authErrorMessage = "Credenciales inválidas";
            return Task.FromResult(AuthenticateResult.Fail(_authErrorMessage));
        }

        var claims = new[] { new Claim(ClaimTypes.Name, username) };
        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }

    protected override async Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.StatusCode = StatusCodes.Status401Unauthorized;
        Response.ContentType = "application/json";

        RespuestaError error = new()
        {
            error = "No autorizado",
            mensaje = _authErrorMessage
        };

        var json = System.Text.Json.JsonSerializer.Serialize(error);
        await Response.WriteAsync(json);
    }
}