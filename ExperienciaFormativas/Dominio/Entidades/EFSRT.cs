using System.ComponentModel.DataAnnotations;

namespace ExperienciaFormativas.Dominio.Entidades
{
    public class EFSRT
    {
        [Key]
        public int IdEFSRT { get; set; }          // Id de la experiencia
        public int IdEstudiante { get; set; }     // FK del estudiante
        public int IdEmpresa { get; set; }        // FK de la empresa
        public int IdDocente { get; set; }        // FK del docente/asesor
        public string NombreExperiencia { get; set; }  // Nombre de la experiencia
        public string Descripcion { get; set; }        // Detalles de la experiencia
        public DateTime FechaInicio { get; set; }      // Fecha de inicio
        public DateTime FechaFin { get; set; }         // Fecha de fin
        public string Estado { get; set; }             // Ej: "En curso", "Finalizada"
    }
}
