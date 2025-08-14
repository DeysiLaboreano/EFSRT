using AutoMapper;
using ExperienciaFormativas.Aplicacion.DTOs;
using ExperienciaFormativas.Dominio.Entidades;

namespace ExperienciaFormativas.Aplicacion.Mapeos
{
    public class EFSRTAppProfile : Profile
    {
        public EFSRTAppProfile()
        {
            CreateMap<EFSRT, EFSRTDTO>().ReverseMap();
        }
    }
}
