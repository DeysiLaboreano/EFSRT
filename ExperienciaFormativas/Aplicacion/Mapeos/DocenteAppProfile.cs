using AutoMapper;
using ExperienciaFormativas.Aplicacion.DTOs;
using ExperienciaFormativas.Dominio.Entidades;
namespace ExperienciaFormativas.Aplicacion.Mapeos
{
    public class DocenteAppProfile : Profile
    {
        public DocenteAppProfile()
        {
            CreateMap<Docente, DocenteDTO>().ReverseMap();
        }
    }
}