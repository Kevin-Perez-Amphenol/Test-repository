using Microsoft.AspNetCore.Mvc;
using TuProyectoMvc.Models;

namespace TuProyectoMvc.Controllers
{
    public class DashboardController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrWhiteSpace(username))
            {
                return RedirectToAction("Login", "Account");
            }

            var permissions = (HttpContext.Session.GetString("Permissions") ?? string.Empty)
                .Split('|', StringSplitOptions.RemoveEmptyEntries)
                .ToList();

            var viewModel = new DashboardViewModel
            {
                User = new UserSessionViewModel
                {
                    Username = HttpContext.Session.GetString("Username") ?? string.Empty,
                    Name = HttpContext.Session.GetString("Name") ?? string.Empty,
                    Role = HttpContext.Session.GetString("Role") ?? string.Empty,
                    RoleName = HttpContext.Session.GetString("RoleName") ?? string.Empty,
                    Permissions = permissions
                },
                Metrics = new List<MetricCardViewModel>
                {
                    new() { Title = "Rutas Activas", Value = "147", Subtitle = "+12 desde ayer", IconClass = "fa-regular fa-file-lines" },
                    new() { Title = "Procesos Completados", Value = "8,247", Subtitle = "+18% este mes", IconClass = "fa-solid fa-circle-check" },
                    new() { Title = "Calidad Promedio", Value = "98.5%", Subtitle = "+0.3% vs mes anterior", IconClass = "fa-solid fa-chart-column" },
                    new() { Title = "Estaciones Activas", Value = "32", Subtitle = "En 8 líneas de producción", IconClass = "fa-solid fa-industry" }
                },
                QuickAccessModules = new List<QuickAccessViewModel>
                {
                    new() { Title = "Gestión de Rutas", Description = "Administrar todas las hojas de ruta", Url = "/RouteManagement/index", AccentClass = "accent-green", IconClass = "fa-regular fa-file-lines" },
                    new() { Title = "Pantallas de Estación", Description = "Vista para operadores en línea", Url = "/StationDisplay/index", AccentClass = "accent-teal", IconClass = "fa-solid fa-desktop" },
                    new() { Title = "Tablet Supervisor", Description = "Control para jefe de línea", Url = "/SupervisorTablet/index", AccentClass = "accent-lime", IconClass = "fa-solid fa-tablet-screen-button" },
                    new() { Title = "Control de Calidad", Description = "Pendiente de migrar", Url = "/QualityControl/index", AccentClass = "accent-blue", IconClass = "fa-solid fa-clipboard-check" },
                    new() { Title = "Alertas Inteligentes", Description = "Pendiente de migrar", Url = "/Alerts/index", AccentClass = "accent-orange", IconClass = "fa-solid fa-triangle-exclamation" },
                    new() { Title = "Trazabilidad", Description = "Pendiente de migrar", Url = "/Traceability/index", AccentClass = "accent-purple", IconClass = "fa-solid fa-magnifying-glass" },
                    new() { Title = "Reportes", Description = "Pendiente de migrar", Url = "/Reports/index", AccentClass = "accent-emerald", IconClass = "fa-solid fa-file-arrow-down" },
                    new() { Title = "Análisis Avanzado", Description = "Pendiente de migrar", Url = "/ProductionDashboard/TableOnly", AccentClass = "accent-indigo", IconClass = "fa-solid fa-chart-line" }
                },
                Routes = new List<RouteCardViewModel>
                {
                    new()
                    {
                        RouteCode = "WI-GO 190",
                        PartNumber = "T6723-8K5-E-DN-L/RENESAS",
                        Status = "Activa",
                        Client = "DAINICHI",
                        Line = "Línea A",
                        Progress = 75,
                        ProgressLabel = "8/10",
                        OperatorCount = "3 Operadores",
                        IssueLabel = "Completadas",
                        HasIssue = false
                    },
                    new()
                    {
                        RouteCode = "WI-GO 185",
                        PartNumber = "T6713-5K-E-DN-L/INDUSTRIAL",
                        Status = "En Pausa",
                        Client = "HONEYWELL",
                        Line = "Línea B",
                        Progress = 45,
                        ProgressLabel = "1 Falla",
                        OperatorCount = "2 Operadores",
                        IssueLabel = "Incidencia",
                        HasIssue = true
                    },
                    new()
                    {
                        RouteCode = "WI-GO 192",
                        PartNumber = "T6615-2K-E-DN-L/AUTOMOTIVE",
                        Status = "Activa",
                        Client = "BOSCH",
                        Line = "Línea C",
                        Progress = 90,
                        ProgressLabel = "9/10",
                        OperatorCount = "4 Operadores",
                        IssueLabel = "Completadas",
                        HasIssue = false
                    }
                },
                ProductionLines = new List<ProductionLineViewModel>
                {
                    new() { Name = "Línea A", Stations = 8, Active = 7, Efficiency = 95 },
                    new() { Name = "Línea B", Stations = 6, Active = 4, Efficiency = 78 },
                    new() { Name = "Línea C", Stations = 10, Active = 10, Efficiency = 98 },
                    new() { Name = "Línea D", Stations = 5, Active = 5, Efficiency = 92 }
                }
            };

            return View(viewModel);
        }
    }
}
