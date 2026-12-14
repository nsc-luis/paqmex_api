using PAQMEX_API.Models.JPG;

namespace PAQMEX_API.Services.JPG
{
    public interface IJPGService
    {
        public Task<List<registroConsulta>> GetRegistros(DateOnly startDate, DateOnly endDate);
        public Task<DateTime?> ObtenerUltimaConsultaRespondida(string consulta);
        public Task<int> ContarRechazosDesde(string consulta, DateTime desde);
        public void agregarRegistroConsulta(string consulta, string parametrosDeConsulta, string? ip, bool rechazada = false);
    }
}
