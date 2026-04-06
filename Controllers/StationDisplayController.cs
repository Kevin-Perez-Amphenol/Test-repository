using Microsoft.AspNetCore.Mvc;
using TuProyectoMvc.Models;

namespace TuProyectoMvc.Controllers
{
    public class StationDisplayController : Controller
    {
        [HttpGet]
        public IActionResult Index(string routeId = "T6723-8K5-E-DN-L", string processId = "burning")
        {
            var user = GetCurrentUser();
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var routes = GetRoutes();
            var selectedRoute = routes.FirstOrDefault(r => r.Id == routeId) ?? routes.First();
            var selectedProcess = selectedRoute.Processes.FirstOrDefault(p => p.Id == processId) ?? selectedRoute.Processes.First();

            var viewModel = new StationDisplayViewModel
            {
                User = user,
                SelectedRouteId = selectedRoute.Id,
                SelectedProcessId = selectedProcess.Id,
                Routes = routes,
                SelectedRoute = selectedRoute,
                SelectedProcess = selectedProcess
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

        private static List<StationRouteViewModel> GetRoutes() => new()
        {
            new StationRouteViewModel
            {
                Id = "T6723-8K5-E-DN-L",
                PartNumber = "T6723-8K5-E-DN-L",
                Description = "CO2 Module RENESAS",
                Client = "DAINICHI",
                Revision = "05",
                Industry = "Industrial",
                ControlPlan = "ES 23-002",
                QualityToday = 98.7m,
                OutputToday = 142,
                Alerts = 1,
                Processes = BuildIndustrialProcesses("ES 23-002")
            },
            new StationRouteViewModel
            {
                Id = "AB6N2-GC14KA143E-37C",
                PartNumber = "AB6N2-GC14KA143E/37C",
                Description = "GC CATH ASSY, 14K ± 0.5% @ 37°C, SHORT SLEEVE",
                Client = "BIOSENSE WEBSTER (J&J)",
                Revision = "02",
                Industry = "Medical",
                ControlPlan = "MD 11-008",
                QualityToday = 99.1m,
                OutputToday = 86,
                Alerts = 0,
                Processes = BuildMedicalProcesses("MD 11-008")
            },
            new StationRouteViewModel
            {
                Id = "A-2073A",
                PartNumber = "A-2073A",
                Description = "OAT Sensor Ford Motor Company",
                Client = "FORD MOTOR COMPANY (SERVICE)",
                Revision = "00",
                Industry = "Automotive",
                ControlPlan = "AU 07-014",
                QualityToday = 97.8m,
                OutputToday = 224,
                Alerts = 2,
                Processes = BuildAutomotiveProcesses("AU 07-014")
            },
            new StationRouteViewModel
            {
                Id = "T3032-1-5K-24-P",
                PartNumber = "T3032-1-5K-24-P",
                Description = "4 TO 20 mA Output Industrial CO2 Sensor",
                Client = "VARIOS",
                Revision = "01",
                Industry = "Industrial Electronics",
                ControlPlan = "IE 19-003",
                QualityToday = 98.4m,
                OutputToday = 118,
                Alerts = 1,
                Processes = BuildElectronicsProcesses("IE 19-003")
            },
            new StationRouteViewModel
            {
                Id = "T6713-5K-E-DN-L",
                PartNumber = "T6713-5K-E-DN-L",
                Description = "Industrial Sensor HONEYWELL",
                Client = "HONEYWELL",
                Revision = "03",
                Industry = "Industrial",
                ControlPlan = "ES 17-004",
                QualityToday = 97.9m,
                OutputToday = 98,
                Alerts = 2,
                Processes = BuildHoneywellProcesses("ES 17-004")
            }
        };

        private static List<StationProcessViewModel> BuildIndustrialProcesses(string controlPlan) => new()
        {
            new StationProcessViewModel
            {
                Id = "burning",
                Step = "20",
                Name = "Ciclado de Temperatura (Burning)",
                IconClass = "fa-solid fa-temperature-half",
                Status = "active",
                Progress = 65,
                TimeRemaining = "1h 23m",
                Instructions = new()
                {
                    "Inicie el perfil de burning requerido para el modelo actual.",
                    "Verifique lote, cantidad y orden de trabajo antes de cargar bandejas.",
                    "Confirme que la cámara esté dentro del rango de temperatura aprobado."
                },
                Specs = new()
                {
                    new StationSpecViewModel { Label = "Número de proceso", Value = "20" },
                    new StationSpecViewModel { Label = "Temperatura objetivo", Value = "125 °C" },
                    new StationSpecViewModel { Label = "Duración", Value = "8 horas" },
                    new StationSpecViewModel { Label = "Control Plan", Value = controlPlan }
                },
                DocumentLinks = new() { "Instrucción WI-GO-190", "Formato de trazabilidad", "Checklist de arranque" },
                VisualGuides = new() { "Carga de bandejas", "Posición correcta del producto", "Secuencia de liberación" }
            },
            new StationProcessViewModel
            {
                Id = "calibration",
                Step = "30",
                Name = "Calibración",
                IconClass = "fa-solid fa-sliders",
                Status = "pending",
                Progress = 20,
                TimeRemaining = "Pendiente",
                Instructions = new()
                {
                    "Ejecute perfil de calibración aprobado.",
                    "Verifique FCAL y concentraciones de gas.",
                    "Registre piezas buenas y malas al cierre."
                },
                Specs = new()
                {
                    new StationSpecViewModel { Label = "Versión FCAL", Value = "1.6.8711" },
                    new StationSpecViewModel { Label = "Concentraciones", Value = "400 ppm / 9000 ppm" },
                    new StationSpecViewModel { Label = "Rango aceptable", Value = "±2%" }
                },
                DocumentLinks = new() { "Formato de calibración", "Matriz de gas", "Control plan" },
                VisualGuides = new() { "Conexión de fixture", "Pantalla de validación" }
            },
            new StationProcessViewModel
            {
                Id = "quality",
                Step = "50",
                Name = "Pruebas Eléctricas y Control de Calidad",
                IconClass = "fa-solid fa-clipboard-check",
                Status = "ready",
                Progress = 0,
                TimeRemaining = "Esperando",
                Instructions = new()
                {
                    "Muestree a 37 °C según C = 0, Índice 1.0.",
                    "Verifique resistencia total dentro de límites aprobados.",
                    "Registre desviaciones y segregue material no conforme."
                },
                Specs = new()
                {
                    new StationSpecViewModel { Label = "R(37)", Value = "13933.98 Ω – 14074.02 Ω" },
                    new StationSpecViewModel { Label = "Nota", Value = "≈ 50 Ω resistencia del alambre" },
                    new StationSpecViewModel { Label = "Frecuencia de muestreo", Value = "Cada hora" }
                },
                DocumentLinks = new() { "Plan de control", "Historial de rechazos", "Guía de inspección" },
                VisualGuides = new() { "Puntos de medición", "Muestreo aprobado" }
            }
        };

        private static List<StationProcessViewModel> BuildMedicalProcesses(string controlPlan) => new()
        {
            new StationProcessViewModel
            {
                Id = "assembly",
                Step = "10",
                Name = "Ensamble y verificación",
                IconClass = "fa-solid fa-screwdriver-wrench",
                Status = "active",
                Progress = 44,
                TimeRemaining = "48m",
                Instructions = new()
                {
                    "Verifique orientación y sleeve correcto.",
                    "Asegure trazabilidad del lote antes del cierre.",
                    "Confirme resistencia nominal en estación de validación."
                },
                Specs = new()
                {
                    new StationSpecViewModel { Label = "Control Plan", Value = controlPlan },
                    new StationSpecViewModel { Label = "Objetivo", Value = "14K ± 0.5% @ 37°C" },
                    new StationSpecViewModel { Label = "Frecuencia", Value = "100%" }
                },
                DocumentLinks = new() { "Instrucción de ensamble", "Checklist médico" },
                VisualGuides = new() { "Secuencia de ensamble", "Posición del sleeve" }
            },
            new StationProcessViewModel
            {
                Id = "inspection",
                Step = "20",
                Name = "Inspección visual",
                IconClass = "fa-solid fa-magnifying-glass",
                Status = "pending",
                Progress = 0,
                TimeRemaining = "En cola",
                Instructions = new()
                {
                    "Inspeccione defectos superficiales.",
                    "Confirme marcado y empaque correcto."
                },
                Specs = new()
                {
                    new StationSpecViewModel { Label = "AQL", Value = "Nivel II" },
                    new StationSpecViewModel { Label = "Control Plan", Value = controlPlan }
                },
                DocumentLinks = new() { "Guía visual", "Plan de inspección" },
                VisualGuides = new() { "Defectos aceptables", "Defectos críticos" }
            }
        };

        private static List<StationProcessViewModel> BuildAutomotiveProcesses(string controlPlan) => new()
        {
            new StationProcessViewModel
            {
                Id = "incoming",
                Step = "10",
                Name = "Recepción y validación",
                IconClass = "fa-solid fa-box-open",
                Status = "ready",
                Progress = 18,
                TimeRemaining = "Por iniciar",
                Instructions = new()
                {
                    "Validar número de parte y etiqueta del cliente.",
                    "Confirmar orden de trabajo liberada.",
                    "Escanear lote antes de ingresar a la línea."
                },
                Specs = new()
                {
                    new StationSpecViewModel { Label = "Control Plan", Value = controlPlan },
                    new StationSpecViewModel { Label = "Cliente", Value = "FORD" },
                    new StationSpecViewModel { Label = "Frecuencia", Value = "100%" }
                },
                DocumentLinks = new() { "Hoja de arranque", "Checklist de escaneo" },
                VisualGuides = new() { "Etiqueta cliente", "Pantalla de liberación" }
            },
            new StationProcessViewModel
            {
                Id = "test",
                Step = "30",
                Name = "Prueba funcional",
                IconClass = "fa-solid fa-gauge-high",
                Status = "active",
                Progress = 61,
                TimeRemaining = "36m",
                Instructions = new()
                {
                    "Conectar sensor al fixture correcto.",
                    "Ejecutar secuencia automática de lectura.",
                    "Registrar piezas NOK para contención inmediata."
                },
                Specs = new()
                {
                    new StationSpecViewModel { Label = "Control Plan", Value = controlPlan },
                    new StationSpecViewModel { Label = "Tiempo ciclo", Value = "42 s" },
                    new StationSpecViewModel { Label = "Rango", Value = "Ver especificación del cliente" }
                },
                DocumentLinks = new() { "Instrucción funcional", "Plan de reacción" },
                VisualGuides = new() { "Conexión correcta", "Resultado esperado" }
            }
        };

        private static List<StationProcessViewModel> BuildElectronicsProcesses(string controlPlan) => new()
        {
            new StationProcessViewModel
            {
                Id = "programming",
                Step = "15",
                Name = "Programación",
                IconClass = "fa-solid fa-microchip",
                Status = "active",
                Progress = 39,
                TimeRemaining = "55m",
                Instructions = new()
                {
                    "Cargar receta aprobada para el modelo.",
                    "Verificar checksum y versión de firmware.",
                    "Liberar solo tarjetas con confirmación OK."
                },
                Specs = new()
                {
                    new StationSpecViewModel { Label = "Control Plan", Value = controlPlan },
                    new StationSpecViewModel { Label = "Firmware", Value = "v2.3.1" },
                    new StationSpecViewModel { Label = "Frecuencia", Value = "100%" }
                },
                DocumentLinks = new() { "Instrucción de programación", "Bitácora de firmware" },
                VisualGuides = new() { "Pantalla de carga", "Secuencia correcta" }
            },
            new StationProcessViewModel
            {
                Id = "verification",
                Step = "25",
                Name = "Verificación eléctrica",
                IconClass = "fa-solid fa-bolt",
                Status = "pending",
                Progress = 0,
                TimeRemaining = "Esperando",
                Instructions = new()
                {
                    "Verificar salida de 4-20 mA.",
                    "Registrar desviaciones antes de empaque final."
                },
                Specs = new()
                {
                    new StationSpecViewModel { Label = "Control Plan", Value = controlPlan },
                    new StationSpecViewModel { Label = "Salida", Value = "4-20 mA" }
                },
                DocumentLinks = new() { "Formato eléctrico", "Plan de control" },
                VisualGuides = new() { "Puntos de prueba" }
            }
        };

        private static List<StationProcessViewModel> BuildHoneywellProcesses(string controlPlan) => new()
        {
            new StationProcessViewModel
            {
                Id = "burning",
                Step = "20",
                Name = "Ciclado de Temperatura (Burning)",
                IconClass = "fa-solid fa-temperature-half",
                Status = "active",
                Progress = 52,
                TimeRemaining = "2h 10m",
                Instructions = new() { "Confirme horno correcto.", "Use perfil T6713 BURNING.", "Registre lote y piezas." },
                Specs = new()
                {
                    new StationSpecViewModel { Label = "Perfil", Value = "T6713 BURNING" },
                    new StationSpecViewModel { Label = "Tiempo", Value = "6 horas" },
                    new StationSpecViewModel { Label = "Control Plan", Value = controlPlan }
                },
                DocumentLinks = new() { "Hoja de ruta", "Checklist de horno" },
                VisualGuides = new() { "Carga correcta" }
            },
            new StationProcessViewModel
            {
                Id = "audit",
                Step = "50",
                Name = "Proceso de Auditoría",
                IconClass = "fa-solid fa-magnifying-glass-chart",
                Status = "pending",
                Progress = 10,
                TimeRemaining = "Pendiente",
                Instructions = new() { "Validar script XML", "Registrar gases de auditoría" },
                Specs = new()
                {
                    new StationSpecViewModel { Label = "Gas auditoría", Value = "400 ppm / 6200 ppm" },
                    new StationSpecViewModel { Label = "Versión FCAL", Value = "1.6.8711" }
                },
                DocumentLinks = new() { "Formato de auditoría" },
                VisualGuides = new() { "Pantalla de auditoría" }
            }
        };

    }
}
