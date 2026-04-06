using Microsoft.AspNetCore.Mvc;
using TuProyectoMvc.Models;

namespace TuProyectoMvc.Controllers
{
    public class RouteManagementController : Controller
    {
        [HttpGet]
        public IActionResult Index(string viewMode = "templates", string searchTerm = "", string filterStatus = "all", string filterLine = "all")
        {
            var user = GetCurrentUser();
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var templates = GetTemplates();
            var batches = GetBatches();

            var filteredTemplates = templates
                .Where(t => string.IsNullOrWhiteSpace(searchTerm)
                    || t.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                    || t.Client.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                    || t.Id.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                    || t.PartNumber.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                .ToList();

            var filteredBatches = batches
                .Where(b => string.IsNullOrWhiteSpace(searchTerm)
                    || b.TemplateName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                    || b.Client.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                    || b.BatchNumber.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                    || b.Supervisor.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                .Where(b => filterStatus == "all" || b.Status == filterStatus)
                .Where(b => filterLine == "all" || b.Line == filterLine)
                .ToList();

            var viewModel = new RouteManagementViewModel
            {
                User = user,
                ViewMode = viewMode,
                SearchTerm = searchTerm,
                FilterStatus = filterStatus,
                FilterLine = filterLine,
                LastSync = "2026-03-24 08:30",
                Templates = filteredTemplates,
                Batches = filteredBatches,
                TotalTemplates = templates.Count,
                ActiveBatches = batches.Count(b => b.Status == "in-progress"),
                PiecesInProcess = batches.Where(b => b.Status == "in-progress").Sum(b => b.Quantity),
                AverageQuality = batches.Any() ? Math.Round(batches.Average(b => b.Quality), 1) : 0
            };

            return View(viewModel);
        }

        private UserSessionViewModel? GetCurrentUser()
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrWhiteSpace(username))
            {
                return null;
            }

            return new UserSessionViewModel
            {
                Username = username,
                Name = HttpContext.Session.GetString("Name") ?? string.Empty,
                Role = HttpContext.Session.GetString("Role") ?? string.Empty,
                RoleName = HttpContext.Session.GetString("RoleName") ?? string.Empty,
                Permissions = (HttpContext.Session.GetString("Permissions") ?? string.Empty)
                    .Split('|', StringSplitOptions.RemoveEmptyEntries)
                    .ToList()
            };
        }

        private static List<RouteTemplateViewModel> GetTemplates() => new()
        {
            new RouteTemplateViewModel
            {
                Id = "TM-DC-23-REV.00",
                PartNumber = "Piezo-Template",
                Name = "Hoja de ruta para Piezo",
                Client = "VARIOS",
                Revision = "00",
                Stations = 4,
                Processes = new() { "Proceso 1", "Proceso 2", "Proceso 3", "Proceso 4" },
                EstimatedTime = "4 horas",
                LastUsed = "2026-03-20",
                TotalBatches = 12,
                AvgQuality = 98.5m,
                SyncStatus = "synced",
                LastSync = "2026-03-24 08:30",
                SourceSystem = "ADA System",
                DocumentType = "Plantilla",
                Area = "Médico",
                Department = "Becton, Dickinson"
            },
            new RouteTemplateViewModel
            {
                Id = "WI-GO-190",
                PartNumber = "T6723-8K5-E-DN-L",
                Name = "T6723-8K5-E-DN-L / RENESAS",
                Client = "DAINICHI",
                Revision = "05",
                Stations = 10,
                Processes = new() { "Burning", "Calibración", "Vibración", "Auditoría", "EOL" },
                EstimatedTime = "8 horas",
                LastUsed = "2026-03-24",
                TotalBatches = 45,
                AvgQuality = 98.5m,
                SyncStatus = "synced",
                LastSync = "2026-03-24 08:30",
                SourceSystem = "ADA System",
                DocumentType = "Hoja de Operaciones para Automotriz",
                Area = "Industrial",
                Department = "Sensores CO2"
            },
            new RouteTemplateViewModel
            {
                Id = "WI-GO-224",
                PartNumber = "T3032-1-5K-24-P",
                Name = "4 to 20 mA Output Industrial CO2 Sensor",
                Client = "VARIOS",
                Revision = "00",
                Stations = 12,
                Processes = new() { "Preparación Cable", "Moldeo", "Soldadura", "Encapsulado", "Filtros", "Prueba Funcional" },
                EstimatedTime = "10 horas",
                LastUsed = "2026-03-22",
                TotalBatches = 28,
                AvgQuality = 99.1m,
                SyncStatus = "synced",
                LastSync = "2026-03-24 07:45",
                SourceSystem = "ADA System",
                DocumentType = "Hoja de Operaciones para Industrial",
                Area = "Electrónica",
                Department = "Manufactura Avanzada"
            }
        };

        private static List<ProductionBatchViewModel> GetBatches() => new()
        {
            new ProductionBatchViewModel
            {
                Id = "BATCH-240324-001",
                TemplateId = "WI-GO-190",
                TemplateName = "T6723-8K5-E-DN-L / RENESAS",
                Client = "DAINICHI",
                Line = "Línea A",
                BatchNumber = "LOT-2026-001",
                Quantity = 270,
                StartDate = "2026-03-24",
                Supervisor = "Juan Pérez",
                Status = "in-progress",
                Progress = 75,
                CurrentStation = "Auditoría",
                Operators = 3,
                Completed = 8,
                Total = 10,
                Quality = 98.2m
            },
            new ProductionBatchViewModel
            {
                Id = "BATCH-240324-002",
                TemplateId = "WI-GO-224",
                TemplateName = "4 to 20 mA Output Industrial CO2 Sensor",
                Client = "VARIOS",
                Line = "Línea C",
                BatchNumber = "LOT-2026-002",
                Quantity = 150,
                StartDate = "2026-03-24",
                Supervisor = "María González",
                Status = "in-progress",
                Progress = 45,
                CurrentStation = "Calibración",
                Operators = 4,
                Completed = 5,
                Total = 12,
                Quality = 99.5m
            },
            new ProductionBatchViewModel
            {
                Id = "BATCH-240323-003",
                TemplateId = "WI-GO-190",
                TemplateName = "T6723-8K5-E-DN-L / RENESAS",
                Client = "DAINICHI",
                Line = "Línea B",
                BatchNumber = "LOT-2026-003",
                Quantity = 100,
                StartDate = "2026-03-23",
                Supervisor = "Carlos Ruiz",
                Status = "completed",
                Progress = 100,
                CurrentStation = "Completado",
                Operators = 0,
                Completed = 8,
                Total = 8,
                Quality = 97.8m
            }
        };
    }
}
