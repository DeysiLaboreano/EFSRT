namespace ExperienciaFormativas.Dominio.Interfaces
{
    public interface IRepositorio<T> where T : class//Template es Plantilla por la tanto  se define la <T>
    {

        //Estos varaibles se implementa en el repositorio.
        Task Crear(T entidad);//Crear una entidad.

        Task Eliminar(T id);//Eliminar por el id.

        Task Actualizar(T entidad);//Actualizar la entidad

        Task<IEnumerable<T>> Listar();//Lista que voy a pasar.

        Task<T> ObtenerPorId(object id);//Obtener por el Id.
    }
}
