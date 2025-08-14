namespace ExperienciaFormativas.Aplicacion.DTOs
{
    public class EstudianteDTO
    {
        public int IdEstudiante { get; set; }
        public string DNI { get; set; }
        public string ApellidosNombres { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string CorreoElectronico { get; set; }
        public string NroCelular { get; set; }
    }
}
