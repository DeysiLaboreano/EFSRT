using ExperienciaFormativas.Dominio.Interfaces;
using ExperienciaFormativas.Infraestructura.Data;
using Microsoft.EntityFrameworkCore;

namespace ExperienciaFormativas.Infraestructura.Repositorios
{
    public class RepositorioEstudiante<T> : IRepositorio<T> where T : class
    {

        //Variables 

        //Aca se gestiona gestiona el DbContexto

        //---------------------------------------------------------------------
        private readonly DbSet<T> _entidad;
        private readonly DbContexto _dbContexto;
        //---------------------------------------------------------------------


        //Se implementa el constructor.
        public RepositorioEstudiante(DbContexto contexto)
        {
            _dbContexto = contexto;
            _entidad = contexto.Set<T>();
        }

        //Metodo para actualizar
        //Vamos a implementar el metodo Actualizar que se encuentra en IRepositorio
        public async Task Actualizar(T entidad)
        {
            //var encontrado = await ObtenerPorId(entidad.Id);---->Este codigo no sirve
            _dbContexto.Entry(entidad).State = EntityState.Modified;
            await _dbContexto.SaveChangesAsync();
        }


        public async Task<T> ObtenerPorId(object id)
        {
            return await _dbContexto.Set<T>().FindAsync(id);
        }


        //Metodo para Crear

        public async Task Crear(T entidad)
        {
            await _entidad.AddAsync(entidad);
            await _dbContexto.SaveChangesAsync();
        }
        //----------------------------------------------------------------------------------
        //Metodo personal para Eliminar por el Id.

        public async Task Eliminar(T entidad)
        {
            _entidad.Remove(entidad);
            await _dbContexto.SaveChangesAsync();
        }
        //----------------------------------------------------------------------------------

        //Implementar el metodo listar.
        public async Task<IEnumerable<T>> Listar()
        {
            return await _entidad.ToListAsync();
        }
    }
}