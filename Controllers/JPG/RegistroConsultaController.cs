using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PAQMEX_API.Security;
using PAQMEX_API.Services.JPG;
using static PAQMEX_API.Services.PAQUETERIAPQ.IPAQUETERIAPQService;

namespace PAQMEX_API.Controllers.JPG
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistroConsultaController : ControllerBase
    {

        private readonly IJPGService _jpgService;
        public RegistroConsultaController(IJPGService jpgService)
        {
            _jpgService = jpgService;
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = RegistroConsultaAuthHandler.SchemeName)]
        public async Task<IActionResult> GetRegistros([FromBody] RangoDeFechas rangoDeFechas)
        {
            if (rangoDeFechas.start_date == null || rangoDeFechas.end_date == null)
            {
                return BadRequest(new
                {
                    error = "Debe proporcionar ambas fechas: start_date y end_date."
                });
            }
            if (rangoDeFechas.start_date > rangoDeFechas.end_date)
            {
                return BadRequest(new
                {
                    error = "start_date no puede ser mayor que end_date."
                });
            }

            var registros = await _jpgService.GetRegistros(rangoDeFechas.start_date.Value, rangoDeFechas.end_date.Value);
            if (registros.Count == 0)
            {
                return NotFound("No se encontraron registros de consultas.");
            }
            return Ok(registros);
        }
    }
}
