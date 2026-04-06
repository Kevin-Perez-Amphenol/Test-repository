using Microsoft.AspNetCore.Mvc;
using TuProyectoMvc.Models;

namespace TuProyectoMvc.Controllers
{
    public class SupervisorTabletController : Controller
    {
        [HttpGet]
        public IActionResult Index(string lineId = "line-a", string routeId = "WI-GO-190", string stepId = "burning", string tab = "process")
        {
            var user = GetCurrentUser();
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var lines = GetLines();
            var routes = GetRoutes();
            var selectedLine = lines.FirstOrDefault(l => l.Id == lineId) ?? lines.First();
            var selectedRoute = routes.FirstOrDefault(r => r.Id == routeId) ?? routes.First();
            var selectedStep = selectedRoute.ProcessSteps.FirstOrDefault(s => s.Id == stepId) ?? selectedRoute.ProcessSteps.First();

            var viewModel = new SupervisorTabletViewModel
            {
                User = user,
                SelectedLineId = selectedLine.Id,
                SelectedRouteId = selectedRoute.Id,
                SelectedStepId = selectedStep.Id,
                Tab = tab,
                Lines = lines,
                Routes = routes,
                SelectedLine = selectedLine,
                SelectedRoute = selectedRoute,
                SelectedStep = selectedStep,
                Document = GetDocument(selectedRoute)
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
                RoleName = HttpContext.Session.GetString("RoleName") ?? string.Empty
            };
        }

        private static List<SupervisorLineViewModel> GetLines() => new()
        {
            new() { Id = "line-a", Name = "Línea A", Status = "active", CurrentRoute = "WI-GO-190", Efficiency = 98.5m },
            new() { Id = "line-b", Name = "Línea B", Status = "maintenance", CurrentRoute = null, Efficiency = 0m },
            new() { Id = "line-c", Name = "Línea C", Status = "active", CurrentRoute = "WI-GO-185", Efficiency = 96.2m },
            new() { Id = "line-d", Name = "Línea D", Status = "inactive", CurrentRoute = null, Efficiency = 0m }
        };

        private static List<SupervisorRouteViewModel> GetRoutes() => new()
        {
            new SupervisorRouteViewModel
            {
                Id = "WI-GO-190",
                Name = "T6723-8K5-E-DN-L / RENESAS",
                PartNumber = "T6723-8K5-E-DN-L",
                Client = "DAINICHI",
                Processes = 10,
                EstimatedTime = "8-10h",
                ControlPlan = "CP-GO-05",
                ProcessSteps = new()
                {
                    new SupervisorProcessStepViewModel
                    {
                        Id = "burning",
                        Name = "Ciclado de Temperatura (Burning)",
                        Step = "20",
                        IconClass = "fa-solid fa-temperature-half",
                        Status = "active",
                        FieldsToFill = new()
                        {
                            new() { Name = "workOrder", Label = "W/O (Orden de Trabajo)", Type = "text", Required = true, Value = "WO-240324-001" },
                            new() { Name = "chipBead", Label = "Chip / Bead Lot", Type = "text", Required = true, Value = "CB-7781-A" },
                            new() { Name = "quantity", Label = "Cantidad", Type = "number", Required = true, Value = "270" },
                            new() { Name = "buenos", Label = "Piezas Buenas", Type = "number", Required = true, Value = "263" },
                            new() { Name = "malos", Label = "Piezas Malas", Type = "number", Required = true, Value = "7" },
                            new() { Name = "operator", Label = "Operador", Type = "select", Required = true, Value = "Juan Pérez", Options = new() { "Juan Pérez", "María González", "Carlos Ruiz", "Ana López" } },
                            new() { Name = "date", Label = "Fecha", Type = "date", Required = true, Value = "2026-03-24" },
                            new() { Name = "perfil_burning", Label = "Perfil utilizado para BURNING", Type = "text", Required = true, Value = "T6713/17 BURNING" },
                            new() { Name = "notes", Label = "Notas y Observaciones", Type = "textarea", Required = false, Value = "Sin incidencias al arranque." }
                        }
                    },
                    new SupervisorProcessStepViewModel
                    {
                        Id = "calibration",
                        Name = "Calibración",
                        Step = "30",
                        IconClass = "fa-solid fa-sliders",
                        Status = "pending",
                        FieldsToFill = new()
                        {
                            new() { Name = "buenos", Label = "Piezas Buenas", Type = "number", Required = true, Value = "0" },
                            new() { Name = "malos", Label = "Piezas Malas", Type = "number", Required = true, Value = "0" },
                            new() { Name = "operator", Label = "Operador", Type = "select", Required = true, Value = "María González", Options = new() { "Juan Pérez", "María González", "Carlos Ruiz", "Ana López" } },
                            new() { Name = "date", Label = "Fecha", Type = "date", Required = true, Value = "2026-03-24" },
                            new() { Name = "perfil_calibracion", Label = "Perfil utilizado para calibración", Type = "text", Required = true, Value = "CAL-REN-02" },
                            new() { Name = "version_fcal", Label = "Versión de FCAL utilizada", Type = "text", Required = true, Value = "1.6.8711" },
                            new() { Name = "gas_concentrations", Label = "Concentraciones de gas verificadas", Type = "text", Required = true, Value = "400 ppm / 9000 ppm" }
                        }
                    },
                    new SupervisorProcessStepViewModel
                    {
                        Id = "audit",
                        Name = "Proceso de Auditoría",
                        Step = "50",
                        IconClass = "fa-solid fa-clipboard-check",
                        Status = "pending",
                        FieldsToFill = new()
                        {
                            new() { Name = "buenos", Label = "Piezas Buenas", Type = "number", Required = true, Value = "0" },
                            new() { Name = "malos", Label = "Piezas Malas", Type = "number", Required = true, Value = "0" },
                            new() { Name = "operator", Label = "Operador", Type = "select", Required = true, Value = "Carlos Ruiz", Options = new() { "Juan Pérez", "María González", "Carlos Ruiz", "Ana López" } },
                            new() { Name = "script_auditoria", Label = "Script utilizado para Auditoría", Type = "text", Required = true, Value = "T6723-8K5-E-DN-L_audit_XML" },
                            new() { Name = "version_fcal", Label = "Versión de FCAL utilizada", Type = "text", Required = true, Value = "1.6.8711" },
                            new() { Name = "gas_audit", Label = "Concentraciones de gas auditoría", Type = "text", Required = true, Value = "400 ppm / 6200 ppm" }
                        }
                    }
                }
            },
            new SupervisorRouteViewModel
            {
                Id = "WI-GO-185",
                Name = "T6713-5K-E-DN-L / INDUSTRIAL",
                PartNumber = "T6713-5K-E-DN-L",
                Client = "HONEYWELL",
                Processes = 8,
                EstimatedTime = "6-8h",
                ControlPlan = "CP-GO-03",
                ProcessSteps = new()
                {
                    new SupervisorProcessStepViewModel
                    {
                        Id = "burning",
                        Name = "Ciclado de Temperatura (Burning)",
                        Step = "20",
                        IconClass = "fa-solid fa-temperature-half",
                        Status = "active",
                        FieldsToFill = new()
                        {
                            new() { Name = "workOrder", Label = "W/O (Orden de Trabajo)", Type = "text", Required = true, Value = "WO-240324-018" },
                            new() { Name = "quantity", Label = "Cantidad", Type = "number", Required = true, Value = "180" },
                            new() { Name = "operator", Label = "Operador", Type = "select", Required = true, Value = "Ana López", Options = new() { "Juan Pérez", "María González", "Carlos Ruiz", "Ana López" } },
                            new() { Name = "perfil_burning", Label = "Perfil utilizado para BURNING", Type = "text", Required = true, Value = "T6713 BURNING" }
                        }
                    }
                }
            }
        };

        private static SupervisorDocumentViewModel GetDocument(SupervisorRouteViewModel route) => new()
        {
            ItemNumber = route.PartNumber,
            ProductDescription = route.Name,
            Revision = "05",
            Client = route.Client,
            ClientPartNumber = route.PartNumber + "-CP",
            WorkOrder = "WO-240324-001",
            LotNumber = "LOT-2026-001",
            Quantity = "270",
            ControlPlan = route.ControlPlan,
            Drawing = "DWG-" + route.Id,
            Pco = "PCO-2026-014",
            Pfmea = "PFMEA-" + route.Id,
            MaterialList = new() { "Housing plástico", "PCB", "Filtro", "Cableado", "Etiqueta", "Empaque" },
            Processes = new()
            {
                new() { Step = "1", Description = "Preparación", SubSteps = new() { "Verificar material", "Liberar lote" } },
                new() { Step = "2", Description = "Burning", SubSteps = new() { "Cargar bandejas", "Configurar perfil", "Validar temperatura" } },
                new() { Step = "3", Description = "Calibración", SubSteps = new() { "Configurar FCAL", "Validar gases", "Guardar resultados" } },
                new() { Step = "4", Description = "Auditoría final", SubSteps = new() { "Muestreo", "Liberación" } }
            },
            CriticalSpecs = "Control de resistencia, temperatura, trazabilidad de lote y validación de gases críticos.",
            RevisionHistory = new()
            {
                new() { Revision = "00", Date = "2026-02-08", Description = "Liberación inicial", Initials = "H. Ramirez" },
                new() { Revision = "05", Date = "2026-03-18", Description = "Actualización de control plan y campos digitales", Initials = "K. Perez" }
            }
        };
    }
}
