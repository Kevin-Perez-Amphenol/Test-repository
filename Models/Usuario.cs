// Este modelo representa la tabla usuarios de la base de datos
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication3.Models
{
    [Table("usuarios")]
    public class Usuario
    {
        // Llave primaria de la tabla usuarios
        [Key]
        [Column("id_usuario")]
        public int IdUsuario { get; set; }

        // Nombre de usuario usado para iniciar sesión
        [Required]
        [StringLength(50)]
        [Column("username")]
        public string Username { get; set; } = string.Empty;

        // Nombre del usuario
        [Required]
        [StringLength(100)]
        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;

        // Apellido del usuario
        [StringLength(100)]
        [Column("apellido")]
        public string? Apellido { get; set; }

        // Correo del usuario
        [StringLength(150)]
        [Column("correo")]
        public string? Correo { get; set; }

        // Contraseña del usuario
        [Required]
        [StringLength(255)]
        [Column("password")]
        public string Password { get; set; } = string.Empty;

        // Estado del usuario, por ejemplo ACTIVO
        [Required]
        [StringLength(20)]
        [Column("estado")]
        public string Estado { get; set; } = string.Empty;

        // Fecha de registro del usuario
        [Column("fecha_registro")]
        public DateTime FechaRegistro { get; set; }

        // Llave foránea al rol
        [Column("id_rol")]
        public int IdRol { get; set; }

        // Llave foránea a la planta del usuario
        [Column("id_planta")]
        public int IdPlanta { get; set; }

        // Propiedad de navegación hacia el rol
        public virtual Rol? Rol { get; set; }
    }
}
