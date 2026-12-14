using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;

namespace PAQMEX_API.Security
{
    // Basic Auth solo para api/RegistroConsulta. Las credenciales se leen de
    // appsettings.json, sección "RegistroConsultaAuth" (Usuario y Password).
    public class RegistroConsultaAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public const string SchemeName = "RegistroConsultaBasic";
        private readonly IConfiguration _configuration;

        public RegistroConsultaAuthHandler(
            IConfiguration configuration,
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            ISystemClock clock)
            : base(options, logger, encoder, clock)
        {
            _configuration = configuration;
        }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.ContainsKey("Authorization"))
                return Task.FromResult(AuthenticateResult.Fail("Missing Authorization Header"));

            string? usuarioValido = _configuration["RegistroConsultaAuth:Usuario"];
            string? passwordValido = _configuration["RegistroConsultaAuth:Password"];
            if (string.IsNullOrEmpty(usuarioValido) || string.IsNullOrEmpty(passwordValido))
                return Task.FromResult(AuthenticateResult.Fail("Autenticación no configurada"));

            try
            {
                var authHeader = System.Net.Http.Headers.AuthenticationHeaderValue.Parse(Request.Headers["Authorization"]!);
                if (!"Basic".Equals(authHeader.Scheme, StringComparison.OrdinalIgnoreCase))
                    return Task.FromResult(AuthenticateResult.Fail("Invalid Authorization Header"));

                var credentials = Encoding.UTF8.GetString(Convert.FromBase64String(authHeader.Parameter ?? string.Empty)).Split(':', 2);
                if (credentials.Length != 2)
                    return Task.FromResult(AuthenticateResult.Fail("Invalid Authorization Header"));

                bool usuarioOk = Iguales(credentials[0].ToLowerInvariant(), usuarioValido.ToLowerInvariant());
                bool passwordOk = Iguales(credentials[1], passwordValido);
                if (!usuarioOk || !passwordOk)
                    return Task.FromResult(AuthenticateResult.Fail("Usuario o contraseña invalida"));

                var claims = new[] { new Claim(ClaimTypes.Name, credentials[0]) };
                var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, Scheme.Name));
                return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name)));
            }
            catch
            {
                return Task.FromResult(AuthenticateResult.Fail("Invalid Authorization Header"));
            }
        }

        protected override Task HandleChallengeAsync(AuthenticationProperties properties)
        {
            Response.Headers["WWW-Authenticate"] = "Basic realm=\"RegistroConsulta\", charset=\"UTF-8\"";
            return base.HandleChallengeAsync(properties);
        }

        // Comparación en tiempo constante para no filtrar información por tiempos de respuesta.
        private static bool Iguales(string a, string b) =>
            CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(a), Encoding.UTF8.GetBytes(b));
    }
}
