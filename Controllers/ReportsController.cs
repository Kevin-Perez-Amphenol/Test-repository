using Microsoft.AspNetCore.Mvc;
using TuProyectoMvc.Models;

namespace TuProyectoMvc.Controllers
{
    public class ReportsController : Controller
    {
        [HttpGet]
        public IActionResult Index(string activeTab = "templates")
        {
            if (string.IsNullOrWhiteSpace(HttpContext.Session.GetString("Username")))
                return RedirectToAction("Login", "Account");

            var vm = new ReportsViewModel
            {
                ActiveTab = activeTab,
                Metrics = new List<QualityMetricViewModel>
                {
                    new() { Label = "Plantillas Activas", Value = "3", Subtitle = "Listas para uso", IconClass = "fa-regular fa-file-lines", AccentClass = "accent-green" },
                    new() { Label = "Generados Hoy", Value = "14", Subtitle = "PDF y Excel", IconClass = "fa-solid fa-file-arrow-down", AccentClass = "accent-blue" },
                    new() { Label = "Programados", Value = "7", Subtitle = "Automatizados", IconClass = "fa-solid fa-calendar-days", AccentClass = "accent-purple" },
                    new() { Label = "Enviados por Email", Value = "29", Subtitle = "Últimas 24 horas", IconClass = "fa-solid fa-envelope", AccentClass = "accent-orange" }
                },
                Templates = new List<ReportTemplateViewModel>
                {
                    new() { Name = "Reporte Diario de Producción", Description = "Resumen de líneas, lotes y cumplimiento por turno.", Frequency = "Diario", Audience = "Supervisores", Format = "PDF", Status = "Activo" },
                    new() { Name = "Análisis Semanal de Calidad", Description = "FPY, rechazos, defectos y lotes aprobados.", Frequency = "Semanal", Audience = "Calidad / Gerencia", Format = "PDF + Excel", Status = "Activo" },
                    new() { Name = "Reporte Mensual de Defectos", Description = "Pareto de defectos y procesos críticos.", Frequency = "Mensual", Audience = "Ingeniería", Format = "Excel", Status = "Activo" }
                },
                GeneratedReports = new List<GeneratedReportViewModel>
                {
                    new() { Name = "Reporte Diario de Producción - 16 Ene 2024", GeneratedAt = "16/Ene 06:00", GeneratedBy = "Scheduler", Format = "PDF", Status = "Enviado" },
                    new() { Name = "Análisis Semanal de Calidad - Semana 2", GeneratedAt = "15/Ene 18:00", GeneratedBy = "Carlos Ruiz", Format = "Excel", Status = "Disponible" },
                    new() { Name = "Trazabilidad por Cliente - DAINICHI", GeneratedAt = "15/Ene 16:15", GeneratedBy = "Arturo Valdez", Format = "PDF", Status = "Disponible" }
                },
                ScheduledReports = new List<ScheduledReportViewModel>
                {
                    new() { Name = "Producción diario", Schedule = "Lun-Vie 06:00", NextRun = "17/Ene 06:00", Delivery = "qa@empresa.local", Owner = "Scheduler" },
                    new() { Name = "Calidad semanal", Schedule = "Viernes 18:00", NextRun = "19/Ene 18:00", Delivery = "calidad@empresa.local", Owner = "Carlos Ruiz" },
                    new() { Name = "Cierre mensual", Schedule = "Último día del mes 17:30", NextRun = "31/Ene 17:30", Delivery = "gerencia@empresa.local", Owner = "Ana Rodríguez" }
                }
            };

            return View(vm);
        }
    }
}
