using Microsoft.AspNetCore.Mvc;
using TuProyectoMvc.Models;

namespace TuProyectoMvc.Controllers
{
    public class NewRouteCreationController : Controller
    {
        [HttpGet]
        public IActionResult Index(string documentType = "route")
        {
            if (string.IsNullOrWhiteSpace(HttpContext.Session.GetString("Username")))
                return RedirectToAction("Login", "Account");

            var vm = new NewRouteCreationViewModel
            {
                DocumentType = documentType,
                RouteNumber = documentType == "route" ? "WI-GO 224" : "CP-GO 13",
                PartNumber = "T3032-1-5K-24-P",
                Client = "VARIOS",
                Area = "Producción",
                Department = "Ingeniería",
                AvailableAreas = new List<string> { "Producción", "Calidad", "Ingeniería", "Materiales" },
                AvailableDepartments = new List<string> { "Ingeniería", "Manufactura", "Calidad" },
                Processes = new List<NewRouteProcessViewModel>
                {
                    new() { Step = 10, Name = "Desforre", Machine = "Pinzas / semi automática", Duration = "10 min", Notes = "Desforrar 1/4 pulgada" },
                    new() { Step = 20, Name = "Soldadura", Machine = "Cautín", Duration = "15 min", Notes = "Controlar temperatura conforme VA-GO 23" },
                    new() { Step = 30, Name = "Inspección", Machine = "Visual", Duration = "5 min", Notes = "Registrar en FS-PD 01" }
                }
            };

            return View(vm);
        }
    }
}
