using ExperienciaFormativas.Aplicacion.DTOs;

namespace ExperienciaFormativas.Aplicacion.Servicios
{
    public interface IEFSRTAppServicio
    {
        Task<IEnumerable<EFSRTDTO>> Listar();
        Task Crear(EFSRTDTO efsrt);
        Task<EFSRTDTO> ObtenerPorId(int id);
        Task Actualizar(EFSRTDTO efsrt);
        Task Eliminar(int id);
    }
}
