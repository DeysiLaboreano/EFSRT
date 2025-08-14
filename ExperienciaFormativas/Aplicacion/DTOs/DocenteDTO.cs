namespace ExperienciaFormativas.Aplicacion.DTOs
{
   
    //1
    //Creamos los atributos que vamos a utilizar de acuerdo a nuestras necesidades.
    public class DocenteDTO
    {
        public int IdDocente { get; set; }
        public string DNI { get; set; }
        public string ApellidosNombres { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string CorreoElectronico { get; set; }
        public string NroCelular { get; set; }
    }

}


