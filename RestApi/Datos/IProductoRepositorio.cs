using RestApi.Entidades;

namespace RestApi.Datos
{
    public interface IProductoRepositorio
    {
        Task<List<Productos>> ObtenerTodosAsync();

        Task<Productos?> ObtenerPorIdAsync(int id);

        Task<List<Productos>> ObtenerPorCategoriaAsync(int categoriaId);

        Task<int> AgregarAsync(Productos p);

        Task<int> ActualizarAsync(Productos p);

        Task<int> EliminarAsync(int id);
    }
}
