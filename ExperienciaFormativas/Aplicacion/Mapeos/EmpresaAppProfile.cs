using AutoMapper;
using ExperienciaFormativas.Aplicacion.DTOs;
using ExperienciaFormativas.Dominio.Entidades;

namespace ExperienciaFormativas.Aplicacion.Mapeos
{
    public class EmpresaAppProfile: Profile
    {
        public EmpresaAppProfile()
        {
            CreateMap<Empresa, EmpresaDTO>().ReverseMap();
        }
    }
}
