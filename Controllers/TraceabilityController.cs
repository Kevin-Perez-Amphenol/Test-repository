using Microsoft.AspNetCore.Mvc;
using TuProyectoMvc.Models;

namespace TuProyectoMvc.Controllers
{
    public class TraceabilityController : Controller
    {
        [HttpGet]
        public IActionResult Index(string activeTab = "materials", string searchTerm = "")
        {
            if (string.IsNullOrWhiteSpace(HttpContext.Session.GetString("Username")))
                return RedirectToAction("Login", "Account");

            var vm = new TraceabilityViewModel
            {
                ActiveTab = activeTab,
                SearchTerm = searchTerm,
                Product = new TraceabilityProductViewModel
                {
                    LotNumber = "LOT-2024-001",
                    SerialNumber = "SN-T6723-000145",
                    ProductName = "CO2 Module Sensor",
                    PartNumber = "T6723-8K5-E-DN-L",
                    Client = "DAINICHI",
                    Status = "Aprobado",
                    BuildDate = "15/Ene/2024 18:45",
                    WorkOrder = "WO-2024-001",
                    Route = "WI-GO 190"
                },
                Materials = new List<TraceabilityMaterialViewModel>
                {
                    new() { Name = "Resistencia 10K Ohm", Lot = "MAT-10K-445", Supplier = "Vishay", Status = "Liberado", Notes = "MIR completado" },
                    new() { Name = "Cable AWG 22", Lot = "CAB-22-118", Supplier = "Belden", Status = "Liberado", Notes = "Color y calibre verificados" },
                    new() { Name = "Housing plástico", Lot = "HSG-908", Supplier = "Plastimex", Status = "Aprobado", Notes = "Sin deformación visual" }
                },
                Processes = new List<TraceabilityProcessViewModel>
                {
                    new() { Name = "Burning", Station = "EST-04", Operator = "Juan Pérez", Timestamp = "15/Ene 09:30", Status = "Completado", Result = "9 hrs dentro de especificación" },
                    new() { Name = "Calibración", Station = "EST-05", Operator = "María González", Timestamp = "15/Ene 18:30", Status = "Completado", Result = "FCAL OK" },
                    new() { Name = "Vibración", Station = "EST-06", Operator = "Ana Martínez", Timestamp = "15/Ene 20:30", Status = "Completado", Result = "Sin incidencias" }
                },
                QualityChecks = new List<TraceabilityQualityCheckViewModel>
                {
                    new() { Checkpoint = "Resistencia", Result = "OK", Value = "10.01K", Inspector = "Carlos Ruiz", Timestamp = "15/Ene 18:34" },
                    new() { Checkpoint = "Capacitancia", Result = "OK", Value = "99.8nF", Inspector = "Carlos Ruiz", Timestamp = "15/Ene 18:35" },
                    new() { Checkpoint = "Inspección visual", Result = "OK", Value = "Sin daño", Inspector = "María González", Timestamp = "15/Ene 20:50" }
                },
                Personnel = new List<TraceabilityPersonnelViewModel>
                {
                    new() { Name = "Juan Pérez", Role = "Operador", Certification = "Burning Nivel 2", Shift = "A", Status = "Vigente" },
                    new() { Name = "María González", Role = "Supervisor", Certification = "Calibración Nivel 3", Shift = "A", Status = "Vigente" },
                    new() { Name = "Ana Martínez", Role = "Calidad", Certification = "Auditoría de proceso", Shift = "B", Status = "Vigente" }
                }
            };

            return View(vm);
        }
    }
}
