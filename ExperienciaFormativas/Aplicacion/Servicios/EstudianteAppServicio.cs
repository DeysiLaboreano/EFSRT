using AutoMapper;
using ExperienciaFormativas.Aplicacion.DTOs;
using ExperienciaFormativas.Dominio.Entidades;
using ExperienciaFormativas.Dominio.Interfaces;

namespace ExperienciaFormativas.Aplicacion.Servicios
{
    public class EstudianteAppServicio : IEstudianteAppServicio
    {
        private readonly IRepositorio<Estudiante> _repositorioEstudiante;
        private readonly IMapper _mapeador;

        public EstudianteAppServicio(IRepositorio<Estudiante> repositorio, IMapper mapeador)
        {
            _repositorioEstudiante = repositorio;
            _mapeador = mapeador;
        }

        public async Task Actualizar(EstudianteDTO estudianteDto)
        {
            var entidad = _mapeador.Map<Estudiante>(estudianteDto);
            await _repositorioEstudiante.Actualizar(entidad);
        }

       

        public async Task Crear(EstudianteDTO estudianteDto)
        {
            var estudiante = _mapeador.Map<Estudiante>(estudianteDto);
            await _repositorioEstudiante.Crear(estudiante);
            estudianteDto.IdEstudiante = estudiante.IdEstudiante;
        }


        public async Task Eliminar(int id)
        {
            var entidad = await _repositorioEstudiante.ObtenerPorId(id);
            if (entidad != null)
                await _repositorioEstudiante.Eliminar(entidad);
        }

        public async Task<IEnumerable<EstudianteDTO>> Listar()
        {
            var estudiante = await _repositorioEstudiante.Listar();
            return _mapeador.Map<IEnumerable<EstudianteDTO>>(estudiante);
        }

        public async Task<EstudianteDTO> ObtenerPorId(int id)
        {
            var estudiante = await _repositorioEstudiante.ObtenerPorId(id);
            return _mapeador.Map<EstudianteDTO>(estudiante);
        }

       
    }

}
