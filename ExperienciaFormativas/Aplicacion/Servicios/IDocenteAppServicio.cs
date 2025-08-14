using ExperienciaFormativas.Aplicacion.DTOs;

namespace ExperienciaFormativas.Aplicacion.Servicios
{
    public interface IDocenteAppServicio
    {
        Task<IEnumerable<DocenteDTO>> Listar();
        Task Crear(DocenteDTO docente);
        Task<DocenteDTO> ObtenerPorId(int id);
        Task Actualizar(DocenteDTO docente);
        Task Eliminar(int id);
    }
}
