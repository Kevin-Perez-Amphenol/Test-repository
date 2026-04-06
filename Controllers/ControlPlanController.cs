using Microsoft.AspNetCore.Mvc;
using TuProyectoMvc.Models;

namespace TuProyectoMvc.Controllers
{
    public class ControlPlanController : Controller
    {
        [HttpGet]
        public IActionResult Index(string searchTerm = "")
        {
            if (string.IsNullOrWhiteSpace(HttpContext.Session.GetString("Username")))
                return RedirectToAction("Login", "Account");

            var vm = new ControlPlanViewModel
            {
                SearchTerm = searchTerm,
                PlanNumber = "CP-GO 05",
                PartNumber = "T6723-8K5-E-DN-L",
                Client = "DAINICHI",
                Revision = "02",
                Owner = "Arturo Valdez",
                TeamMembers = new List<string> { "Roberto Araiza", "Arturo Valdez", "Alexander Lopez", "Julio Lopez" },
                Metrics = new List<QualityMetricViewModel>
                {
                    new() { Label = "Procesos", Value = "6", Subtitle = "Incluidos en el plan", IconClass = "fa-solid fa-list-check", AccentClass = "accent-green" },
                    new() { Label = "Características especiales", Value = "2", Subtitle = "Marcadas como críticas", IconClass = "fa-solid fa-star", AccentClass = "accent-orange" },
                    new() { Label = "Frecuencia", Value = "100%", Subtitle = "Procesos críticos", IconClass = "fa-solid fa-repeat", AccentClass = "accent-blue" },
                    new() { Label = "Revisión", Value = "02", Subtitle = "Versión vigente", IconClass = "fa-solid fa-code-branch", AccentClass = "accent-purple" }
                },
                Rows = new List<ControlPlanRowViewModel>
                {
                    new() { ProcessNumber = "10", ProcessName = "Recibo", Characteristics = "Registro de Inspección (MIR)", Specification = "Según MIR", Method = "Visual", Sample = "Según MIR", ReactionPlan = "Seguir procedimiento de Producto No Conforme", SpecialCharacteristic = false },
                    new() { ProcessNumber = "40", ProcessName = "Burning", Characteristics = "Perfil de burning", Specification = "Según VA-GO-26", Method = "Visual", Sample = "100%", ReactionPlan = "Detener lote y notificar a supervisor", SpecialCharacteristic = false },
                    new() { ProcessNumber = "50", ProcessName = "Calibración", Characteristics = "Perfil de calibración", Specification = "FCAL versión vigente", Method = "Pasa/Falla", Sample = "100%", ReactionPlan = "Bloquear lote y recalibrar", SpecialCharacteristic = true },
                    new() { ProcessNumber = "60", ProcessName = "Vibración", Characteristics = "Tiempo y fixture", Specification = "90 min ± 5 min", Method = "Registro automático", Sample = "100%", ReactionPlan = "Repetir corrida", SpecialCharacteristic = true }
                }
            };

            return View(vm);
        }
    }
}
