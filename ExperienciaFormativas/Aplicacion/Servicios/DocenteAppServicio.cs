using AutoMapper;
using ExperienciaFormativas.Aplicacion.DTOs;
using ExperienciaFormativas.Dominio.Entidades;
using ExperienciaFormativas.Dominio.Interfaces;

namespace ExperienciaFormativas.Aplicacion.Servicios
{
    public class DocenteAppServicio : IDocenteAppServicio
    {
        private readonly IRepositorio<Docente> _repositorioDocente;
        private readonly IMapper _mapeador;

        public DocenteAppServicio(IRepositorio<Docente> repositorio, IMapper mapeador)
        {
            _repositorioDocente = repositorio;
            _mapeador = mapeador;
        }

        public async Task Actualizar(DocenteDTO docenteDto)
        {
            var entidad = _mapeador.Map<Docente>(docenteDto);
            await _repositorioDocente.Actualizar(entidad);
        }

        public async Task Crear(DocenteDTO docenteDto)
        {
            var docente = _mapeador.Map<Docente>(docenteDto);
            await _repositorioDocente.Crear(docente);
            docenteDto.IdDocente = docente.IdDocente;
        }

        public async Task Eliminar(int id)
        {
            var entidad = await _repositorioDocente.ObtenerPorId(id);
            if (entidad != null)
                await _repositorioDocente.Eliminar(entidad);
        }

        public async Task<IEnumerable<DocenteDTO>> Listar()
        {
            var docentes = await _repositorioDocente.Listar();
            return _mapeador.Map<IEnumerable<DocenteDTO>>(docentes);
        }

        public async Task<DocenteDTO> ObtenerPorId(int id)
        {
            var docente = await _repositorioDocente.ObtenerPorId(id);
            return _mapeador.Map<DocenteDTO>(docente);
        }
    }

}
