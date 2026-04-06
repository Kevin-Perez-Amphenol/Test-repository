using GM_Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace TuProyectoMvc.Controllers
{
    public class QualityControlController : Controller
    {
        [HttpGet]
        public IActionResult Index(string activeTab = "pending", string searchTerm = "")
        {
            if (string.IsNullOrWhiteSpace(HttpContext.Session.GetString("Username")))
            {
                return RedirectToAction("Login", "Account");
            }

            var pending = new List<QualityBatchViewModel>
            {
                new()
                {
                    Id = "WO-2024-001",
                    PartNumber = "T6723-8K5-E-DN-L",
                    Client = "DAINICHI",
                    Quantity = 270,
                    Supervisor = "Arturo Valdez",
                    Inspector = "Pendiente",
                    Line = "Línea A",
                    Processes = 10,
                    CompletedProcesses = 10,
                    QualityScore = 98.5m,
                    Status = "Pendiente Inspección",
                    Priority = "Alta",
                    CompletedDate = "15/Ene/2024"
                },
                new()
                {
                    Id = "WO-2024-002",
                    PartNumber = "T6713-5K-E-DN-L",
                    Client = "HONEYWELL",
                    Quantity = 180,
                    Supervisor = "Roberto Araiza",
                    Inspector = "Pendiente",
                    Line = "Línea B",
                    Processes = 9,
                    CompletedProcesses = 9,
                    QualityScore = 97.8m,
                    Status = "Pendiente Inspección",
                    Priority = "Media",
                    CompletedDate = "15/Ene/2024"
                }
            };

            var approved = new List<QualityBatchViewModel>
            {
                new()
                {
                    Id = "WO-2024-003",
                    PartNumber = "T6615-2K-E-DN-L",
                    Client = "BOSCH",
                    Quantity = 450,
                    Supervisor = "Luis Herrera",
                    Inspector = "María González",
                    Line = "Línea C",
                    Processes = 8,
                    CompletedProcesses = 8,
                    QualityScore = 99.2m,
                    Status = "Aprobado",
                    Priority = "Baja",
                    ApprovedDate = "14/Ene/2024",
                    Defects = 0
                }
            };

            var rejected = new List<QualityBatchViewModel>
            {
                new()
                {
                    Id = "WO-2024-004",
                    PartNumber = "T6723-8K5-E-DN-L",
                    Client = "DAINICHI",
                    Quantity = 270,
                    Supervisor = "Carlos Ruiz",
                    Inspector = "Carlos Ruiz",
                    Line = "Línea A",
                    Processes = 10,
                    CompletedProcesses = 10,
                    QualityScore = 85.2m,
                    Status = "Rechazado",
                    Priority = "Alta",
                    RejectedDate = "13/Ene/2024",
                    Defects = 12,
                    Reason = "Fallas en proceso de calibración"
                }
            };

            var vm = new QualityControlViewModel
            {
                SearchTerm = searchTerm,
                ActiveTab = activeTab,
                PendingInspectionCount = pending.Count,
                ApprovedTodayCount = approved.Count,
                ApprovalRate = 96.8m,
                DefectsFoundCount = rejected.Sum(x => x.Defects),
                PendingBatches = pending,
                ApprovedBatches = approved,
                RejectedBatches = rejected,
                AnalyticsApproved = approved.Count,
                AnalyticsRejected = rejected.Count,
                AnalyticsPending = pending.Count,
                DefectMetrics = new List<QualityDefectMetricViewModel>
                {
                    new() { ProcessName = "Calibración", Percentage = 58.3m },
                    new() { ProcessName = "Vibración", Percentage = 25.0m },
                    new() { ProcessName = "Empaque", Percentage = 16.7m }
                }
            };

            return View(vm);
        }
    }
}
