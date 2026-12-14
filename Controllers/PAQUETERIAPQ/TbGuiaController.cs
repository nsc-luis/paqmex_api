using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PAQMEX_API.Services.JPG;
using PAQMEX_API.Services.PAQUETERIAPQ;
using static PAQMEX_API.Services.PAQUETERIAPQ.IPAQUETERIAPQService;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PAQMEX_API.Controllers.PAQUETERIAPQ
{
    //[Route("api/[controller]")]
    [Route("api/v1/guias/entregas/consulta")]
    [ApiController]
    public class TbGuiaController : ControllerBase
    {
        private const string NombreConsulta = "urrea/api/v1/guias/entregas/consulta";
        private static readonly TimeSpan IntervaloMinimo = TimeSpan.FromMinutes(5);
        private const int MaxRechazosRegistrados = 3;
        private const string MensajeLimite = "Este endpoint: api/v1/guias/entregas/consulta solo responde cada 5 min.";

        // Evita que dos peticiones simultáneas pasen la validación de 5 min al mismo tiempo.
        private static readonly SemaphoreSlim _candado = new SemaphoreSlim(1, 1);

        private readonly IPAQUETERIAPQService _paqueteriapqService;
        private readonly IJPGService _jpgService;
        public TbGuiaController(IPAQUETERIAPQService paqueteriapqService, IJPGService jpgService)
        {
            _paqueteriapqService = paqueteriapqService;
            _jpgService = jpgService;
        }
        [HttpPost]
        [Authorize]
        public async Task<ActionResult> Post([FromBody] RangoDeFechas rangoDeFechas)
        {
            try
            {
                if (rangoDeFechas.start_date == null || rangoDeFechas.end_date == null)
                {
                    return BadRequest(new
                    {
                        error = "Debe proporcionar ambas fechas: start_date y end_date."
                    });
                }

                string parametros = JsonConvert.SerializeObject(rangoDeFechas);
                string? ip = ObtenerIpCliente();

                await _candado.WaitAsync();
                try
                {
                    DateTime? ultima = await _jpgService.ObtenerUltimaConsultaRespondida(NombreConsulta);
                    if (ultima.HasValue && DateTime.Now - ultima.Value < IntervaloMinimo)
                    {
                        // Solo se registran los primeros rechazos después de cada consulta respondida.
                        if (await _jpgService.ContarRechazosDesde(NombreConsulta, ultima.Value) < MaxRechazosRegistrados)
                        {
                            _jpgService.agregarRegistroConsulta(NombreConsulta, parametros, ip, rechazada: true);
                        }
                        return StatusCode(StatusCodes.Status429TooManyRequests, MensajeLimite);
                    }

                    // Se registra antes de consultar para que la siguiente petición ya vea esta hora.
                    _jpgService.agregarRegistroConsulta(NombreConsulta, parametros, ip);
                }
                finally
                {
                    _candado.Release();
                }

                var guias = await _paqueteriapqService.getGuias(rangoDeFechas);
                return Ok(guias);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        private string? ObtenerIpCliente()
        {
            var ip = HttpContext.Connection.RemoteIpAddress;
            if (ip == null) return null;
            if (ip.IsIPv4MappedToIPv6) ip = ip.MapToIPv4();
            return ip.ToString();
        }
    }
}
