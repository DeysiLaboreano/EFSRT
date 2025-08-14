using ExperienciaFormativas.Aplicacion.DTOs;

namespace ExperienciaFormativas.Aplicacion.Servicios
{
    public interface IEmpresaAppServicio
    {
        Task<IEnumerable<EmpresaDTO>> Listar();
        Task Crear(EmpresaDTO empresa);
        Task<EmpresaDTO> ObtenerPorId(int id);
        Task Actualizar(EmpresaDTO empresa);
        Task Eliminar(int id);
    }
}
