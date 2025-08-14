using System.ComponentModel.DataAnnotations;

namespace ExperienciaFormativas.Dominio.Entidades
{
    public class Docente
    {
        [Key]
        public int IdDocente { get; set; }
        public string DNI { get; set; }
        public string ApellidosNombres { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string CorreoElectronico { get; set; }
        public string NroCelular { get; set; }
    }
}
