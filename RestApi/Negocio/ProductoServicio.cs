namespace RestApi.Negocio;
using RestApi.Datos;
using RestApi.Entidades;


public class ProductoServicio(IProductoRepositorio repo, ICategoriaRepositorio categorias)
{
    public Task<List<Productos>> ObtenerTodosAsync() => repo.ObtenerTodosAsync();

    public async Task<Productos> ObtenerPorIdAsync(int id)
    {
        var producto = await repo.ObtenerPorIdAsync(id);
        if (producto is null)
            throw new KeyNotFoundException($"No existe el producto {id}.");     // 404
        return producto;
    }

    public async Task<List<Productos>> ObtenerPorCategoriaAsync(int categoriaId)
    {
        if (await categorias.ObtenerPorIdAsync(categoriaId) is null)
            throw new KeyNotFoundException($"No existe la categoría {categoriaId}.");  // 404
        return await repo.ObtenerPorCategoriaAsync(categoriaId);
    }

    public async Task<int> AgregarAsync(Productos p)
    {
        await ValidarAsync(p);
        return await repo.AgregarAsync(p);
    }

    public async Task ActualizarAsync(Productos p)
    {
        await ValidarAsync(p);
        var filas = await repo.ActualizarAsync(p);
        if (filas == 0)
            throw new KeyNotFoundException($"No existe el producto {p.Id}.");   // 404
    }

    public async Task EliminarAsync(int id)
    {
        var filas = await repo.EliminarAsync(id);
        if (filas == 0)
            throw new KeyNotFoundException($"No existe el producto {id}.");     // 404
    }

    private async Task ValidarAsync(Productos p)
    {
        if (string.IsNullOrWhiteSpace(p.Nombre))
            throw new ArgumentException("El nombre del producto es obligatorio.");  // 400

        if (p.Nombre.Length > 100)
            throw new ArgumentException("El nombre no puede superar los 100 caracteres.");

        if (string.IsNullOrWhiteSpace(p.UnidadMedida))
            throw new ArgumentException("La unidad de medida es obligatoria.");

        if (p.UnidadMedida.Length > 30)
            throw new ArgumentException("La unidad de medida no puede superar los 30 caracteres.");

        if (p.PrecioCompra <= 0)
            throw new ArgumentException("El precio de compra debe ser mayor a 0.");

        if (p.Stock < 0)
            throw new ArgumentException("El stock no puede ser negativo.");

        if (await categorias.ObtenerPorIdAsync(p.CategoriaId) is null)
            throw new ArgumentException($"La categoría {p.CategoriaId} no existe.");  // 400

        p.Nombre = p.Nombre.Trim();
        p.Descripcion = (p.Descripcion ?? "").Trim();
        p.UnidadMedida = p.UnidadMedida.Trim();
    }
}



