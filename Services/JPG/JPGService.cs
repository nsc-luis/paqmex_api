using Microsoft.EntityFrameworkCore;
using PAQMEX_API.Models.JPG;

namespace PAQMEX_API.Services.JPG
{
    public class JPGService : IJPGService
    {
        private readonly JPGContext _contextJPG;
        public JPGService(JPGContext contextJPG)
        {
            _contextJPG = contextJPG;
        }

        // Registros cuyo timestamp cae entre startDate 00:00:00 y endDate 23:59:59 (inclusive).
        public async Task<List<registroConsulta>> GetRegistros(DateOnly startDate, DateOnly endDate)
        {
            DateTime desde = startDate.ToDateTime(TimeOnly.MinValue);
            DateTime hastaExclusivo = endDate.AddDays(1).ToDateTime(TimeOnly.MinValue);

            return await _contextJPG.registroConsultas
                .AsNoTracking()
                .Where(r => r.timestamp >= desde && r.timestamp < hastaExclusivo)
                .OrderByDescending(r => r.timestamp)
                .ToListAsync();
        }

        // Fecha y hora de la última consulta que sí se respondió (los intentos rechazados no cuentan).
        public async Task<DateTime?> ObtenerUltimaConsultaRespondida(string consulta)
        {
            return await _contextJPG.registroConsultas
                .AsNoTracking()
                .Where(r => r.consulta == consulta && !r.rechazada)
                .OrderByDescending(r => r.timestamp)
                .Select(r => (DateTime?)r.timestamp)
                .FirstOrDefaultAsync();
        }

        // Cuántos rechazos (rechazada = 1) se han registrado después de la fecha indicada.
        public async Task<int> ContarRechazosDesde(string consulta, DateTime desde)
        {
            return await _contextJPG.registroConsultas
                .AsNoTracking()
                .CountAsync(r => r.consulta == consulta && r.rechazada && r.timestamp > desde);
        }

        public void agregarRegistroConsulta(string consulta, string parametrosDeConsulta, string? ip, bool rechazada = false)
        {
            registroConsulta nuevoRegistro = new registroConsulta
            {
                consulta = consulta,
                parametrosDeConsulta = parametrosDeConsulta,
                timestamp = DateTime.Now,
                ip = ip,
                rechazada = rechazada
            };
            _contextJPG.registroConsultas.Add(nuevoRegistro);
            _contextJPG.SaveChanges();
        }
    }
}
