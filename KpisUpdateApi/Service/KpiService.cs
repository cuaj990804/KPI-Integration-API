using Hangfire;
using KpisUpdateApi.Dto;

namespace KpisUpdateApi.Service
{
    public interface IKpiService
    {
        Task ProcesarYEnviarAsync(ScanDto scan);
    }
    public class KpiService : IKpiService
    {

        private readonly HttpClient _httpClient;

        public KpiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        [AutomaticRetry(Attempts = 3)]
        public async Task ProcesarYEnviarAsync(ScanDto scan)
        {
            // 🔹 VALIDACIONES
            if (scan.ProgramId == 0)
                return;

            if (scan.Fecha.DayOfWeek == DayOfWeek.Saturday ||
                scan.Fecha.DayOfWeek == DayOfWeek.Sunday)
                return;

            if (scan.Hora < TimeSpan.FromHours(7) ||
                scan.Hora > TimeSpan.FromHours(17))
                return;

            // 🔹 ENVÍO A API EXTERNA
            var response = await _httpClient.PostAsJsonAsync(
                "http://192.168.1.1:8084/api/ScannerProductionApi/SaveScan",
                scan
            );

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Error enviando scan");
            }
        }


    }
}
