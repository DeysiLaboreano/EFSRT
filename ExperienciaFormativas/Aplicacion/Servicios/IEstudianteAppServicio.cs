using ExperienciaFormativas.Aplicacion.DTOs;

namespace ExperienciaFormativas.Aplicacion.Servicios
{
    public interface IEstudianteAppServicio
    {
        Task<IEnumerable<EstudianteDTO>> Listar();
        Task Crear(EstudianteDTO estudiante);
        Task<EstudianteDTO> ObtenerPorId(int id);
        Task Actualizar(EstudianteDTO estudiante);
        Task Eliminar(int id);
    }
}
