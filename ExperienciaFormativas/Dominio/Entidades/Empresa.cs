using System.ComponentModel.DataAnnotations;

namespace ExperienciaFormativas.Dominio.Entidades
{
    public class Empresa
    {
        [Key]
        public int IdEmpresa { get; set; }
        public string RUC { get; set; }
        public string Nombre { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string CorreoElectronico { get; set; }
        public string NroCelular { get; set; }

    }
}
