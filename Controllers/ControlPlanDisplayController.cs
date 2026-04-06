using Microsoft.AspNetCore.Mvc;
using TuProyectoMvc.Models;

namespace TuProyectoMvc.Controllers
{
    public class ControlPlanDisplayController : Controller
    {
        [HttpGet]
        public IActionResult Index(string? selectedPlanId = null, string? selectedProcessNumber = null, string searchTerm = "")
        {
            if (string.IsNullOrWhiteSpace(HttpContext.Session.GetString("Username")))
                return RedirectToAction("Login", "Account");

            var plans = new List<ControlPlanDisplayItemViewModel>
            {
                new()
                {
                    Id = "cp-go-05",
                    PlanNumber = "CP-GO 05",
                    PartNumber = "T6723-8K5-E-DN-L",
                    Description = "CO2 Module Sensor",
                    Client = "DAINICHI",
                    Industry = "Industrial",
                    Revision = "02",
                    OriginalDate = "06/May/2019",
                    RevisionDate = "25/Mar/2024",
                    KeyContact = "Arturo Valdez",
                    Supplier = "THERMOMETRICS",
                    Plant = "Tijuana",
                    Team = new List<string> { "Roberto Araiza", "Arturo Valdez", "Alexander Lopez" },
                    Processes = new List<ControlPlanDisplayProcessViewModel>
                    {
                        new() { ProcessNumber = "10", ProcessName = "Recibo", Description = "Entrada de componentes", Equipment = "Según material", Characteristics = "Registro MIR", Specification = "Según MIR", Tolerance = "Según MIR", Technique = "Visual", SampleSize = "Según MIR", Frequency = "Según MIR", ControlMethod = "Según MIR", ReactionPlan = "Seguir procedimiento de producto no conforme" },
                        new() { ProcessNumber = "40", ProcessName = "Ciclo térmico", Description = "Cámara ambiental", Equipment = "Cámara ambiental", Characteristics = "Perfil de burning", Specification = "Según VA-GO-26", Tolerance = "Perfil aceptado", Technique = "Visual", SampleSize = "100%", Frequency = "Each part", ControlMethod = "De acuerdo a WI-GO 190", ReactionPlan = "Seguir procedimiento de producto no conforme" },
                        new() { ProcessNumber = "50", ProcessName = "Calibración", Description = "Cámaras de calibración", Equipment = "Cámaras T6723", Characteristics = "Perfil de calibración", Specification = "FCAL vigente", Tolerance = "Software FCAL", Technique = "Pasa/Falla", SampleSize = "100%", Frequency = "Each part", ControlMethod = "De acuerdo a WI-GO 190", ReactionPlan = "Seguir procedimiento de producto no conforme", SpecialCharacteristic = true }
                    }
                },
                new()
                {
                    Id = "cp-go-13",
                    PlanNumber = "CP-GO 13",
                    PartNumber = "T3032-1-5K-24-P",
                    Description = "Automotive CO2 Sensor Module",
                    Client = "VARIOS",
                    Industry = "Electrónica",
                    Revision = "00",
                    OriginalDate = "22/May/2024",
                    RevisionDate = "22/May/2024",
                    KeyContact = "Arturo Valdez",
                    Supplier = "Thermometrics",
                    Plant = "Tijuana",
                    Team = new List<string> { "Eduardo Romero", "Roberto Araiza", "Salvador Lemus" },
                    Processes = new List<ControlPlanDisplayProcessViewModel>
                    {
                        new() { ProcessNumber = "1", ProcessName = "Desforre", Description = "Corte del conector", Equipment = "Pinzas manuales", Characteristics = "1/4 pulgada (+/- 1/8)", Specification = "De acuerdo a WI-GO 224", Tolerance = "Vernier", Technique = "1 por lote", SampleSize = "1", Frequency = "Por lote", ControlMethod = "Conforme a WI-GO 224", ReactionPlan = "Seguir procedimiento de producto no conforme" },
                        new() { ProcessNumber = "2", ProcessName = "Soldadura", Description = "Conectar cable al backplane", Equipment = "Cautín", Characteristics = "Orientación de la placa", Specification = "Registrar temperatura", Tolerance = "Termómetro", Technique = "1 al inicio de turno", SampleSize = "1", Frequency = "Inicio de turno", ControlMethod = "Control de temperatura", ReactionPlan = "Seguir procedimiento de producto no conforme", SpecialCharacteristic = true }
                    }
                }
            };

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                plans = plans.Where(p => p.PlanNumber.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                    || p.PartNumber.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                    || p.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                    || p.Client.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            var selectedPlan = plans.FirstOrDefault(p => p.Id == selectedPlanId) ?? plans.First();
            var selectedProcess = selectedPlan.Processes.FirstOrDefault(p => p.ProcessNumber == selectedProcessNumber) ?? selectedPlan.Processes.First();

            var vm = new ControlPlanDisplayViewModel
            {
                SearchTerm = searchTerm,
                SelectedPlanId = selectedPlan.Id,
                SelectedProcessNumber = selectedProcess.ProcessNumber,
                Plans = plans,
                SelectedPlan = selectedPlan,
                SelectedProcess = selectedProcess
            };

            return View(vm);
        }
    }
}
