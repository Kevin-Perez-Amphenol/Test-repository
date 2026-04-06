// Este modelo representa la tabla roles de la base de datos
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication3.Models
{
    [Table("roles")]
    public class Rol
    {
        // Llave primaria de la tabla roles
        [Key]
        [Column("id_rol")]
        public int IdRol { get; set; }

        // Nombre del rol, por ejemplo ADMIN, SUPERVISOR, OPERADOR o CALIDAD
        [Required]
        [StringLength(50)]
        [Column("nombre_rol")]
        public string NombreRol { get; set; } = string.Empty;

        // Descripción del rol
        [StringLength(150)]
        [Column("descripcion")]
        public string? Descripcion { get; set; }

        // Fecha de registro del rol
        [Column("fecha_registro")]
        public DateTime FechaRegistro { get; set; }

        // Relación inversa con usuarios
        public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
    }
}
