using AutoMapper;
using ExperienciaFormativas.Aplicacion.DTOs;
using ExperienciaFormativas.Dominio.Entidades;

namespace ExperienciaFormativas.Aplicacion.Mapeos
{
    public class EstudianteAppProfile : Profile
    {
        public EstudianteAppProfile()
        {
            CreateMap<Estudiante, EstudianteDTO>().ReverseMap();
        }

    }
}
