using GM_Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace TuProyectoMvc.Controllers
{
    public class AnalyticsController : Controller
    {
        [HttpGet]
        public IActionResult Index(string activeTab = "oee", string selectedLine = "all", string selectedPeriod = "week")
        {
            if (string.IsNullOrWhiteSpace(HttpContext.Session.GetString("Username")))
            {
                return RedirectToAction("Login", "Account");
            }

            // Este modelo alimenta la vista fuertemente tipada de Análisis.
            var vm = new AdvancedAnalyticsViewModel
            {
                ActiveTab = activeTab,
                SelectedLine = selectedLine,
                SelectedPeriod = selectedPeriod,
                OeeAvailability = 92.1m,
                OeePerformance = 89.5m,
                OeeQuality = 95.0m,
                OeeOverall = 87.4m,
                TotalDowntimeMinutes = 96,
                MtbfHours = 18.4m,
                MttrHours = 1.6m,
                ProductionLines = new List<ProductionLineMetricViewModel>
                {
                    new() { Line = "Línea A", Produced = 1240, Target = 1200, Efficiency = 103.3m },
                    new() { Line = "Línea B", Produced = 980, Target = 1000, Efficiency = 98.0m },
                    new() { Line = "Línea C", Produced = 1435, Target = 1400, Efficiency = 102.5m },
                    new() { Line = "Línea D", Produced = 860, Target = 900, Efficiency = 95.6m }
                },
                QualityTrend = new List<QualityTrendMetricViewModel>
                {
                    new() { Day = "Semana 1", Fpy = 96.2m, Defects = 14 },
                    new() { Day = "Semana 2", Fpy = 97.1m, Defects = 11 },
                    new() { Day = "Semana 3", Fpy = 95.8m, Defects = 17 },
                    new() { Day = "Semana 4", Fpy = 98.0m, Defects = 8 }
                },
                ParetoDefects = new List<ParetoDefectMetricViewModel>
                {
                    new() { Defect = "Calibración", Count = 34, Percentage = 48.6m },
                    new() { Defect = "Etiquetado", Count = 18, Percentage = 25.7m },
                    new() { Defect = "Soldadura", Count = 11, Percentage = 15.7m },
                    new() { Defect = "Empaque", Count = 7, Percentage = 10.0m }
                },
                CycleTimes = new List<CycleTimeMetricViewModel>
                {
                    new() { Process = "Burning", Average = 540, Target = 520, Variance = 20 },
                    new() { Process = "Calibración", Average = 120, Target = 115, Variance = 5 },
                    new() { Process = "Vibración", Average = 90, Target = 95, Variance = -5 },
                    new() { Process = "Empaque", Average = 25, Target = 25, Variance = 0 }
                },
                DowntimeReasons = new List<DowntimeMetricViewModel>
                {
                    new() { Reason = "Setup", Minutes = 42 },
                    new() { Reason = "Mantenimiento", Minutes = 25 },
                    new() { Reason = "Material", Minutes = 18 },
                    new() { Reason = "Calidad", Minutes = 11 }
                }
            };

            return View(vm);
        }
    }
}
