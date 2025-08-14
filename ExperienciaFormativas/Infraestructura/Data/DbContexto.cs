using ExperienciaFormativas.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace ExperienciaFormativas.Infraestructura.Data
{
    public class DbContexto : DbContext
    {
        public DbContexto(DbContextOptions<DbContexto> opciones) : base(opciones) { }

        public DbSet<Docente> Docentes { get; set; }
        public DbSet<Estudiante> Estudiantes { get; set; }
      

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Docente>().HasKey(d => d.IdDocente); // ✅ agrega clave primaria
            modelBuilder.Entity<Docente>().ToTable("Docentes");

            modelBuilder.Entity<Estudiante>().HasKey(d => d.IdEstudiante); // ✅ agrega clave primaria
            modelBuilder.Entity<Estudiante>().ToTable("Estudiantes");

            modelBuilder.Entity<Empresa>().HasKey(d => d.IdEmpresa); // ✅ agrega clave primaria
            modelBuilder.Entity<Empresa>().ToTable("Empresas");

            modelBuilder.Entity<EFSRT>().HasKey(d => d.IdEFSRT); // ✅ agrega clave primaria
            modelBuilder.Entity<EFSRT>().ToTable("EFSRT");
        }

       
    }
}