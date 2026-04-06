using Microsoft.AspNetCore.Mvc;
using TuProyectoMvc.Models;

namespace TuProyectoMvc.Controllers
{
    public class RouteSheetController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            if (string.IsNullOrWhiteSpace(HttpContext.Session.GetString("Username")))
                return RedirectToAction("Login", "Account");

            var vm = new RouteSheetViewModel
            {
                RouteNumber = "WI-GO 190",
                Title = "Hoja de Ruta Digital",
                Revision = "Rev. 03",
                PartNumber = "T6723-8K5-E-DN-L",
                Client = "DAINICHI",
                WorkOrder = "WO-2024-001",
                Quantity = "270 piezas",
                CurrentStation = "60 - Vibración",
                ProgressPercent = 60,
                Steps = new List<RouteSheetStepViewModel>
                {
                    new() { Id = 10, Name = "Recibo", Status = "completed", IconClass = "fa-solid fa-box-open" },
                    new() { Id = 20, Name = "Incoming", Status = "completed", IconClass = "fa-regular fa-file-lines" },
                    new() { Id = 30, Name = "Kit", Status = "completed", IconClass = "fa-solid fa-layer-group" },
                    new() { Id = 40, Name = "Burning", Status = "completed", IconClass = "fa-solid fa-fire" },
                    new() { Id = 50, Name = "Calibración", Status = "completed", IconClass = "fa-solid fa-gears" },
                    new() { Id = 60, Name = "Vibración", Status = "in-progress", IconClass = "fa-solid fa-wave-square" },
                    new() { Id = 70, Name = "Auditoría", Status = "pending", IconClass = "fa-regular fa-eye" },
                    new() { Id = 80, Name = "EOL", Status = "pending", IconClass = "fa-solid fa-circle-check" },
                    new() { Id = 90, Name = "Termociclado", Status = "pending", IconClass = "fa-solid fa-temperature-half" },
                    new() { Id = 100, Name = "Empaque", Status = "pending", IconClass = "fa-solid fa-box" }
                },
                Materials = new List<string>
                {
                    "Resistencia 10K Ohm lote MAT-10K-445",
                    "Cable AWG 22 lote CAB-22-118",
                    "Cámara ambiental certificada",
                    "Multímetro Fluke 8845A calibrado"
                },
                Instructions = new List<string>
                {
                    "Validar número de parte y revisión antes de iniciar.",
                    "Registrar operador y hora al abrir cada proceso.",
                    "No continuar al siguiente paso si existe resultado NG.",
                    "Escanear serial y WO al finalizar la estación."
                }
            };

            return View(vm);
        }
    }
}
