// Este contexto conecta la aplicación con SQL Server y mapea las tablas necesarias
using Microsoft.EntityFrameworkCore;

namespace WebApplication3.Models
{
    public class AppDbContext : DbContext
    {
        // Constructor del contexto
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Tabla de producción ya existente en el proyecto
        public DbSet<ProductionRecord> ProductionRecords => Set<ProductionRecord>();

        // Tabla usuarios para login
        public DbSet<Usuario> Usuarios => Set<Usuario>();

        // Tabla roles para login
        public DbSet<Rol> Roles => Set<Rol>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Mapeo de la tabla de producción
            modelBuilder.Entity<ProductionRecord>(entity =>
            {
                entity.ToTable("Produccion_Tests_V2");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.SourceFile).HasColumnName("Source_File").HasMaxLength(260);
                entity.Property(e => e.TestDate).HasColumnName("TEST_DATE").HasColumnType("date");
                entity.Property(e => e.TestTime).HasColumnName("TEST_TIME");
                entity.Property(e => e.TestResults).HasColumnName("TEST_RESULTS").HasMaxLength(20);
                entity.Property(e => e.Resistance).HasColumnName("RESISTANCE");
                entity.Property(e => e.Capacitance).HasColumnName("CAPACITANCE");
                entity.Property(e => e.ResistanceLimitLower).HasColumnName("RESISTANCE_LIMIT_LOWER");
                entity.Property(e => e.ResistanceLimitUpper).HasColumnName("RESISTANCE_LIMIT_UPPER");
                entity.Property(e => e.CapacitanceLimitLower).HasColumnName("CAPACITANCE_LIMIT_LOWER");
                entity.Property(e => e.CapacitanceLimitUpper).HasColumnName("CAPACITANCE_LIMIT_UPPER");
                entity.Property(e => e.ReadingType).HasColumnName("READING_TYPE").HasMaxLength(50);
                entity.Property(e => e.ImportedAt).HasColumnName("Imported_At").HasColumnType("datetime2(0)");
                entity.Property(e => e.FileOffset).HasColumnName("File_Offset");
            });

            // Mapeo de la tabla roles
            modelBuilder.Entity<Rol>(entity =>
            {
                entity.ToTable("roles");
                entity.HasKey(e => e.IdRol);

                entity.Property(e => e.IdRol).HasColumnName("id_rol");
                entity.Property(e => e.NombreRol).HasColumnName("nombre_rol").HasMaxLength(50);
                entity.Property(e => e.Descripcion).HasColumnName("descripcion").HasMaxLength(150);
                entity.Property(e => e.FechaRegistro).HasColumnName("fecha_registro");
            });

            // Mapeo de la tabla usuarios y su relación con roles
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("usuarios");
                entity.HasKey(e => e.IdUsuario);

                entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
                entity.Property(e => e.Username).HasColumnName("username").HasMaxLength(50);
                entity.Property(e => e.Nombre).HasColumnName("nombre").HasMaxLength(100);
                entity.Property(e => e.Apellido).HasColumnName("apellido").HasMaxLength(100);
                entity.Property(e => e.Correo).HasColumnName("correo").HasMaxLength(150);
                entity.Property(e => e.Password).HasColumnName("password").HasMaxLength(255);
                entity.Property(e => e.Estado).HasColumnName("estado").HasMaxLength(20);
                entity.Property(e => e.FechaRegistro).HasColumnName("fecha_registro");
                entity.Property(e => e.IdRol).HasColumnName("id_rol");
                entity.Property(e => e.IdPlanta).HasColumnName("id_planta");

                entity.HasOne(e => e.Rol)
                      .WithMany(r => r.Usuarios)
                      .HasForeignKey(e => e.IdRol)
                      .HasConstraintName("FK_usuarios_roles");
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
