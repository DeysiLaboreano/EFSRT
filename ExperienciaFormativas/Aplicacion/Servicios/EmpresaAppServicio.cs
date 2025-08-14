using AutoMapper;
using ExperienciaFormativas.Aplicacion.DTOs;
using ExperienciaFormativas.Dominio.Entidades;
using ExperienciaFormativas.Dominio.Interfaces;

namespace ExperienciaFormativas.Aplicacion.Servicios
{
    public class EmpresaAppServicio : IEmpresaAppServicio
    {
        private readonly IRepositorio<Empresa> _repositorioEmpresa;
        private readonly IMapper _mapeador;

        public EmpresaAppServicio(IRepositorio<Empresa> repositorio, IMapper mapeador)
        {
            _repositorioEmpresa = repositorio;
            _mapeador = mapeador;
        }

        public async Task Actualizar(EmpresaDTO empresaDto)
        {
            var entidad = _mapeador.Map<Empresa>(empresaDto);
            await _repositorioEmpresa.Actualizar(entidad);
        }

        public async Task Crear(EmpresaDTO empresaDto)
        {
            var empresa = _mapeador.Map<Empresa>(empresaDto);
            await _repositorioEmpresa.Crear(empresa);
            empresaDto.IdEmpresa = empresa.IdEmpresa;
        }

        public async Task Eliminar(int id)
        {
            var entidad = await _repositorioEmpresa.ObtenerPorId(id);
            if (entidad != null)
                await _repositorioEmpresa.Eliminar(entidad);
        }

        public async Task<IEnumerable<EmpresaDTO>> Listar()
        {
            var empresas = await _repositorioEmpresa.Listar();
            return _mapeador.Map<IEnumerable<EmpresaDTO>>(empresas);
        }

        public async Task<EmpresaDTO> ObtenerPorId(int id)
        {
            var empresa = await _repositorioEmpresa.ObtenerPorId(id);
            return _mapeador.Map<EmpresaDTO>(empresa);
        }
    }

}
