// Este controlador maneja el inicio y cierre de sesión usando la base de datos
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuProyectoMvc.Models;
using WebApplication3.Models;

namespace TuProyectoMvc.Controllers
{
    public class AccountController : Controller
    {
        // Contexto de base de datos inyectado por DI
        private readonly AppDbContext _context;

        // Constructor del controlador
        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            // Si ya existe sesión, redirigir al dashboard
            if (!string.IsNullOrWhiteSpace(HttpContext.Session.GetString("Username")))
            {
                return RedirectToAction("Index", "Dashboard");
            }

            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            // Validar campos del formulario
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Limpiar valores para evitar problemas por espacios
            var username = model.Username.Trim();
            var password = model.Password.Trim();

            // Buscar el usuario activo en la base de datos incluyendo su rol
            var user = await _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u =>
                    u.Username == username &&
                    u.Password == password &&
                    u.Estado == "ACTIVO");

            // Si no existe o no coincide, regresar al login con error
            if (user == null)
            {
                model.ErrorMessage = "Usuario o contraseña incorrectos.";
                return View(model);
            }

            // Obtener permisos básicos según el rol
            var permissions = ObtenerPermisos(user.Rol?.NombreRol);

            // Guardar datos en sesión
            HttpContext.Session.SetString("UserId", user.IdUsuario.ToString());
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("Name", $"{user.Nombre} {user.Apellido}".Trim());
            HttpContext.Session.SetString("Role", ObtenerRoleCode(user.Rol?.NombreRol));
            HttpContext.Session.SetString("RoleName", user.Rol?.Descripcion ?? user.Rol?.NombreRol ?? string.Empty);
            HttpContext.Session.SetString("Permissions", string.Join("|", permissions));
            HttpContext.Session.SetString("PlantId", user.IdPlanta.ToString());

            return RedirectToAction("Index", "Dashboard");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            // Limpiar toda la sesión al cerrar sesión
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }

        // Este método convierte el nombre del rol de BD al código interno del sistema
        private static string ObtenerRoleCode(string? roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
            {
                return string.Empty;
            }

            return roleName.Trim().ToUpperInvariant() switch
            {
                "ADMIN" => "admin",
                "SUPERVISOR" => "supervisor",
                "OPERADOR" => "operator",
                "CALIDAD" => "quality",
                _ => roleName.Trim().ToLowerInvariant()
            };
        }

        // Este método devuelve permisos de ejemplo según el rol
        private static List<string> ObtenerPermisos(string? roleName)
        {
            return (roleName ?? string.Empty).Trim().ToUpperInvariant() switch
            {
                "ADMIN" => new List<string>
                {
                    "Todas las funciones",
                    "Gestión de usuarios",
                    "Configuración del sistema"
                },
                "SUPERVISOR" => new List<string>
                {
                    "Crear lotes",
                    "Modificar procesos",
                    "Ver reportes",
                    "Gestionar operadores"
                },
                "OPERADOR" => new List<string>
                {
                    "Ver procesos",
                    "Registrar datos",
                    "Ver instrucciones"
                },
                "CALIDAD" => new List<string>
                {
                    "Inspeccionar productos",
                    "Generar reportes",
                    "Aprobar lotes"
                },
                _ => new List<string>()
            };
        }
    }
}
