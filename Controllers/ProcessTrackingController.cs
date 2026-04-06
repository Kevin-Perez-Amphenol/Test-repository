using Microsoft.AspNetCore.Mvc;
using TuProyectoMvc.Models;

namespace TuProyectoMvc.Controllers
{
    public class ProcessTrackingController : Controller
    {
        [HttpGet]
        public IActionResult Index(string activeTab = "timeline", string? selectedLotId = null)
        {
            if (string.IsNullOrWhiteSpace(HttpContext.Session.GetString("Username")))
                return RedirectToAction("Login", "Account");

            var lots = new List<TrackedLotViewModel>
            {
                new() { Id = "LOT-2024-001", PartNumber = "T6723-8K5-E-DN-L", Client = "DAINICHI", Status = "in-progress", Line = "Línea A", ProgressLabel = "6/10 pasos" },
                new() { Id = "LOT-2024-002", PartNumber = "T6713-5K-E-DN-L", Client = "HONEYWELL", Status = "completed", Line = "Línea B", ProgressLabel = "10/10 pasos" },
                new() { Id = "LOT-2024-003", PartNumber = "T6615-2K-E-DN-L", Client = "BOSCH", Status = "pending", Line = "Línea C", ProgressLabel = "2/10 pasos" }
            };
            var selected = lots.FirstOrDefault(x => x.Id == selectedLotId) ?? lots.First();

            var vm = new ProcessTrackingViewModel
            {
                ActiveTab = activeTab,
                SelectedLotId = selected.Id,
                SelectedLot = selected,
                Lots = lots,
                Steps = new List<TrackedStepViewModel>
                {
                    new() { Name = "Recibo", Status = "completed", Duration = "30 min", Operator = "AL", Timestamp = "08:00" },
                    new() { Name = "Incoming", Status = "completed", Duration = "45 min", Operator = "AL", Timestamp = "08:30" },
                    new() { Name = "Kit", Status = "completed", Duration = "15 min", Operator = "JL", Timestamp = "09:15" },
                    new() { Name = "Burning", Status = "completed", Duration = "9 hrs", Operator = "JL", Timestamp = "09:30" },
                    new() { Name = "Calibración", Status = "completed", Duration = "2 hrs", Operator = "MR", Timestamp = "18:30" },
                    new() { Name = "Vibración", Status = "in-progress", Duration = "1.5 hrs", Operator = "JL", Timestamp = "20:30" },
                    new() { Name = "Auditoría", Status = "pending", Duration = "-", Operator = "-", Timestamp = "-" }
                },
                Metrics = new List<QualityMetricViewModel>
                {
                    new() { Label = "FPY", Value = "98.4%", Subtitle = "Lote seleccionado", IconClass = "fa-solid fa-circle-check", AccentClass = "accent-green" },
                    new() { Label = "Tiempo total", Value = "13.5 h", Subtitle = "Acumulado", IconClass = "fa-solid fa-clock", AccentClass = "accent-blue" },
                    new() { Label = "Alertas", Value = "2", Subtitle = "Pendientes de revisar", IconClass = "fa-solid fa-bell", AccentClass = "accent-orange" }
                },
                Alerts = new List<string>
                {
                    "La estación de vibración va 8% arriba del tiempo estándar.",
                    "Verificar certificado del fixture antes de auditoría final."
                },
                Bottlenecks = new List<AnalyticsSeriesViewModel>
                {
                    new() { Label = "Burning", Value = 540, Subtitle = "min" },
                    new() { Label = "Calibración", Value = 120, Subtitle = "min" },
                    new() { Label = "Vibración", Value = 90, Subtitle = "min" }
                }
            };

            return View(vm);
        }
    }
}
