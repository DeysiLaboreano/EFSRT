using AutoMapper;
using ExperienciaFormativas.Aplicacion.DTOs;

using ExperienciaFormativas.Dominio.Entidades;
using ExperienciaFormativas.Dominio.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ExperienciaFormativas.Aplicacion.Servicios
{
    public class EFSRTAppServicio : IEFSRTAppServicio
    {
        private readonly IRepositorio<EFSRT> _repositorioEFSRT;
        private readonly IMapper _mapeador;

        public EFSRTAppServicio(IRepositorio<EFSRT> repositorio, IMapper mapeador)
        {
            _repositorioEFSRT = repositorio;
            _mapeador = mapeador;
        }

        public async Task Crear(EFSRTDTO efsrtDto)
        {
            var entidad = _mapeador.Map<EFSRT>(efsrtDto);
            await _repositorioEFSRT.Crear(entidad);
            efsrtDto.IdEFSRT = entidad.IdEFSRT;
        }

        public async Task Actualizar(EFSRTDTO efsrtDto)
        {
            var entidad = _mapeador.Map<EFSRT>(efsrtDto);
            await _repositorioEFSRT.Actualizar(entidad);
        }

        public async Task Eliminar(int id)
        {
            var entidad = await _repositorioEFSRT.ObtenerPorId(id);
            if (entidad != null)
                await _repositorioEFSRT.Eliminar(entidad);
        }

        public async Task<IEnumerable<EFSRTDTO>> Listar()
        {
            var efsrt = await _repositorioEFSRT.Listar();
            return _mapeador.Map<IEnumerable<EFSRTDTO>>(efsrt);
        }

        public async Task<EFSRTDTO> ObtenerPorId(int id)
        {
            var efsrt = await _repositorioEFSRT.ObtenerPorId(id);
            return _mapeador.Map<EFSRTDTO>(efsrt);
        }
    }
}
