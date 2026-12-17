
using MySqlConnector;
using RestApi.Entidades;

namespace RestApi.Datos;


public class ProductoRepositorio(IConfiguration config)
    : IProductoRepositorio
{
    private readonly string _cn =
        config.GetConnectionString("Restaurante")!;

    public async Task<int> AgregarAsync(Productos p)
    {
        await using var cn = new MySqlConnection(_cn);
        await cn.OpenAsync();

        await using var cmd = new MySqlCommand(@"
            INSERT INTO Productos
            (nombre, descripcion, id_categoria, unidad_medida,
             precio_compra, stock, fecha_caducidad, estado, imagen)
            VALUES
            (@nombre, @desc, @cat, @unidad, @precio,
             @stock, @fecha, @estado, @imagen)", cn);

        cmd.Parameters.AddWithValue("@nombre", p.Nombre);
        cmd.Parameters.AddWithValue("@desc", p.Descripcion);
        cmd.Parameters.AddWithValue("@cat", p.CategoriaId);
        cmd.Parameters.AddWithValue("@unidad", p.UnidadMedida);
        cmd.Parameters.AddWithValue("@precio", p.PrecioCompra);
        cmd.Parameters.AddWithValue("@stock", p.Stock);
        cmd.Parameters.AddWithValue(
            "@fecha", (object?)p.FechaCaducidad ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@estado", p.Estado);
        cmd.Parameters.AddWithValue(
            "@imagen", (object?)p.Imagen ?? DBNull.Value);

        await cmd.ExecuteNonQueryAsync();

        return (int)cmd.LastInsertedId;
    }

    public async Task<int> ActualizarAsync(Productos p)
    {
        await using var cn = new MySqlConnection(_cn);
        await cn.OpenAsync();

        await using var cmd = new MySqlCommand(@"
            UPDATE Productos SET
                nombre=@nombre,
                descripcion=@desc,
                id_categoria=@cat,
                unidad_medida=@unidad,
                precio_compra=@precio,
                stock=@stock,
                fecha_caducidad=@fecha,
                estado=@estado,
                imagen=COALESCE(@imagen, imagen)
            WHERE id_producto=@id", cn);

        cmd.Parameters.AddWithValue("@nombre", p.Nombre);
        cmd.Parameters.AddWithValue("@desc", p.Descripcion);
        cmd.Parameters.AddWithValue("@cat", p.CategoriaId);
        cmd.Parameters.AddWithValue("@unidad", p.UnidadMedida);
        cmd.Parameters.AddWithValue("@precio", p.PrecioCompra);
        cmd.Parameters.AddWithValue("@stock", p.Stock);
        cmd.Parameters.AddWithValue(
            "@fecha", (object?)p.FechaCaducidad ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@estado", p.Estado);


        // ************** EXPLICACION DE LO IMPLEMENTADO 
        // este código permite guardar la URL de la imagen en el registro correspondiente de la base de datos,
        // en lugar de guardar la imagen directamente.
        //- p.Imagen: contiene la URL que devuelve Cloudinary.
        //@imagen: es el parámetro que se envía a la consulta SQL.
        // DBNull.Value: significa que, si no hay imagen, se guarda un valor nulo(NULL).
        // Utiliza el ID del producto para saber qué registro debe modificar.

        cmd.Parameters.AddWithValue(
            "@imagen", (object?)p.Imagen ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@id", p.Id);

        return await cmd.ExecuteNonQueryAsync();
    }



    public async Task<int> EliminarAsync(int id)
    {
        await using var cn = new MySqlConnection(_cn);
        await cn.OpenAsync();

        await using var cmd = new MySqlCommand(
            @"UPDATE Productos
              SET estado=0
              WHERE id_producto=@id AND estado=1", cn);

        cmd.Parameters.AddWithValue("@id", id);

        return await cmd.ExecuteNonQueryAsync();
    }

    private const string SelectConCategoria = @"
        SELECT p.id_producto, p.nombre, p.descripcion,
               p.id_categoria, c.Nombre, p.unidad_medida,
               p.precio_compra, p.stock, p.fecha_caducidad,
               p.estado, p.imagen
        FROM Productos p
        INNER JOIN Categorias c ON c.id=p.id_categoria";

    public Task<List<Productos>> ObtenerTodosAsync() =>
        LeerAsync(
            SelectConCategoria +
            " WHERE p.estado=1 ORDER BY c.Nombre, p.nombre");

    public async Task<Productos?> ObtenerPorIdAsync(int id) =>
        (await LeerAsync(
            SelectConCategoria +
            " WHERE p.id_producto=@id AND p.estado=1",
            ("@id", id))).FirstOrDefault();

    public Task<List<Productos>> ObtenerPorCategoriaAsync(
        int categoriaId) =>
        LeerAsync(
            SelectConCategoria +
            " WHERE p.id_categoria=@cat AND p.estado=1 ORDER BY p.nombre",
            ("@cat", categoriaId));

    private async Task<List<Productos>> LeerAsync(
        string sql,
        params (string nombre, object valor)[] parametros)
    {
        var lista = new List<Productos>();

        await using var cn = new MySqlConnection(_cn);
        await cn.OpenAsync();

        await using var cmd = new MySqlCommand(sql, cn);

        foreach (var (nombre, valor) in parametros)
            cmd.Parameters.AddWithValue(nombre, valor);

        await using var dr = await cmd.ExecuteReaderAsync();

        while (await dr.ReadAsync())
        {
            lista.Add(new Productos
            {
                Id = dr.GetInt32(0),
                Nombre = dr.GetString(1),
                Descripcion = dr.IsDBNull(2)
                    ? "" : dr.GetString(2),
                CategoriaId = dr.GetInt32(3),
                Categoria = dr.GetString(4),
                UnidadMedida = dr.GetString(5),
                PrecioCompra = dr.GetDecimal(6),
                Stock = dr.GetInt32(7),
                FechaCaducidad = dr.IsDBNull(8)
                    ? null : dr.GetDateTime(8),
                Estado = dr.GetBoolean(9),
                Imagen = dr.IsDBNull(10)
                    ? null : dr.GetString(10)
            });
        }

        return lista;
    }
}
