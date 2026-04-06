using Microsoft.AspNetCore.Mvc;
using TuProyectoMvc.Models;

namespace TuProyectoMvc.Controllers
{
    public class AlertsController : Controller
    {
        [HttpGet]
        public IActionResult Index(string filterType = "all", string filterPriority = "all", string filterStatus = "Pendiente", string searchTerm = "")
        {
            if (string.IsNullOrWhiteSpace(HttpContext.Session.GetString("Username")))
                return RedirectToAction("Login", "Account");

            var alerts = new List<AlertItemViewModel>
            {
                new() { Id = "ALT-001", Type = "Calidad", Priority = "Alta", Title = "Lote rechazado en inspección", Message = "El lote L-2024-001 fue rechazado. Score de calidad: 78%.", Status = "Pendiente", AssignedTo = "Supervisor Línea A", CreatedAt = "20/Nov 14:30", EntityId = "L-2024-001" },
                new() { Id = "ALT-002", Type = "Mantenimiento", Priority = "Alta", Title = "Equipo requiere calibración urgente", Message = "El multímetro Fluke 87V venció calibración hace 5 días.", Status = "Pendiente", AssignedTo = "Metrología", CreatedAt = "20/Nov 13:10", EntityId = "EQ-001" },
                new() { Id = "ALT-003", Type = "Material", Priority = "Media", Title = "Stock bajo de material crítico", Message = "El material RES-10K tiene inventario para menos de 2 lotes.", Status = "Pendiente", AssignedTo = "Compras", CreatedAt = "20/Nov 09:55", EntityId = "MAT-RES-10K" },
                new() { Id = "ALT-004", Type = "Producción", Priority = "Media", Title = "Proceso fuera de tiempo estándar", Message = "La estación de vibración excedió 18 minutos del estándar.", Status = "Leída", AssignedTo = "Supervisor Línea B", CreatedAt = "19/Nov 18:22", EntityId = "PROC-60" },
                new() { Id = "ALT-005", Type = "Sistema", Priority = "Baja", Title = "Tendencia de defectos detectada", Message = "Se detectó incremento de defectos en la última semana para CP-GO 05.", Status = "Resuelta", AssignedTo = "Ingeniería de Calidad", CreatedAt = "19/Nov 12:40", EntityId = "CP-GO-05" }
            };

            if (filterType != "all") alerts = alerts.Where(x => x.Type == filterType).ToList();
            if (filterPriority != "all") alerts = alerts.Where(x => x.Priority == filterPriority).ToList();
            if (!string.IsNullOrWhiteSpace(filterStatus)) alerts = alerts.Where(x => x.Status == filterStatus).ToList();
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                alerts = alerts.Where(x => x.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                    || x.Message.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                    || x.EntityId.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            var vm = new AlertsViewModel
            {
                FilterType = filterType,
                FilterPriority = filterPriority,
                FilterStatus = filterStatus,
                SearchTerm = searchTerm,
                Alerts = alerts,
                PendingCount = 3,
                HighPriorityCount = 2,
                ResolvedToday = 6,
                Rules = new List<AlertRuleViewModel>
                {
                    new() { Title = "Calidad: Lote rechazado", Condition = "QualityScore < 90%", Priority = "Alta", Destination = "Supervisor + Calidad", Enabled = true },
                    new() { Title = "Calibración vencida", Condition = "Equipo con calibración expirada", Priority = "Alta", Destination = "Metrología", Enabled = true },
                    new() { Title = "Stock bajo de materiales", Condition = "Inventario < 2 lotes", Priority = "Media", Destination = "Compras", Enabled = true },
                    new() { Title = "Proceso fuera de estándar", Condition = "Ciclo > estándar + 10%", Priority = "Media", Destination = "Supervisor", Enabled = true },
                    new() { Title = "Tendencia de defectos", Condition = "> 15% sobre promedio semanal", Priority = "Baja", Destination = "Ingeniería", Enabled = false }
                },
                NotificationChannels = new List<NotificationChannelViewModel>
                {
                    new() { Name = "Correo", Destination = "qa@empresa.local", Events = "Alta prioridad, rechazo, calibración", Enabled = true },
                    new() { Name = "Dashboard", Destination = "Panel principal", Events = "Todas las alertas", Enabled = true },
                    new() { Name = "Teams", Destination = "Canal Producción", Events = "Producción y material", Enabled = false }
                }
            };

            return View(vm);
        }
    }
}
