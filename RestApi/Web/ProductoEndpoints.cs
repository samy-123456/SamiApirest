
using Microsoft.AspNetCore.Mvc;
using RestApi.Entidades;
using RestApi.Negocio;

namespace RestApi.Web;

public static class ProductoEndpoints
{
    public static void MapProductoEndpoints(this WebApplication app)
    {
        var grupo = app.MapGroup("/productos");

        // Consultar todos los productos
        grupo.MapGet("/", async (ProductoServicio s) =>
            Results.Ok(await s.ObtenerTodosAsync()));

        // Consultar producto por ID
        grupo.MapGet("/{id:int}", (
            int id, ProductoServicio s) =>
            Respuestas.Manejar(async () =>
                Results.Ok(await s.ObtenerPorIdAsync(id))));

        // ********************** Registrar producto con imagen ***************+++
        // Angular envía los datos y la imagen, el backend verifica que exista una fotografía,
        // Cloudinary la almacena y devuelve su URL,
        // y finalmente el backend prepara el plato con todos sus datos para guardarlo en la base de datos.

        /// ============== DETALLE ============
        /// - [FromForm] PlatoForm form: recibe los datos del plato y la imagen enviada desde Angular.
        // PlatoServicio s: permite realizar las operaciones necesarias para registrar el plato.
        // ImagenCloudinaryServicio imagenes: permite comunicarse con Cloudinary para subir imágenes.
        /// *if (form.Imagen is null): comprueba que el usuario haya seleccionado una imagen; si no, muestra un error.
 // imagenes.SubirAsync(form.Imagen, "platos"): sube la imagen a Cloudinary, dentro de la carpeta llamada platos,y devuelve su URL.
        /// *var plato = new Plato: crea un nuevo objeto de tipo Plato.
        ///Nombre, Descripcion, Precio y CategoriaId: asignan los datos recibidos desde Angular.
        ///Imagen = imagenUrl: guarda en el objeto la URL de la imagen que devuelve Cloudinary.

        grupo.MapPost("/", async (
            [FromForm] ProductoForm form,
            ProductoServicio s,
            ImagenCloudinaryServicio imagenes) =>
            Respuestas.Manejar(async () =>
            {
                if (form.Imagen is null)
                    throw new ArgumentException(
                        "La imagen es obligatoria al registrar.");

                var imagenUrl = await imagenes.SubirAsync(
                    form.Imagen, "productos");

                var producto = new Productos
                {
                    Nombre = form.Nombre,
                    Descripcion = form.Descripcion,
                    CategoriaId = form.CategoriaId,
                    UnidadMedida = form.UnidadMedida,
                    PrecioCompra = form.PrecioCompra,
                    Stock = form.Stock,
                    FechaCaducidad = form.FechaCaducidad,
                    Imagen = imagenUrl,
                    Estado = true
                };

                producto.Id = await s.AgregarAsync(producto);

                return Results.Created(
                    $"/productos/{producto.Id}", producto);
            }))
            .RequireAuthorization("SoloAdmin")
            .DisableAntiforgery();

        // Actualizar producto
        grupo.MapPut("/{id:int}", async (
            int id,
            [FromForm] ProductoForm form,
            ProductoServicio s,
            ImagenCloudinaryServicio imagenes) =>
            Respuestas.Manejar(async () =>
            {
                var anterior = await s.ObtenerPorIdAsync(id);

                var imagenUrl = form.Imagen is null
                    ? anterior.Imagen
                    : await imagenes.SubirAsync(
                        form.Imagen, "productos");

                var producto = new Productos
                {
                    Id = id,
                    Nombre = form.Nombre,
                    Descripcion = form.Descripcion,
                    CategoriaId = form.CategoriaId,
                    UnidadMedida = form.UnidadMedida,
                    PrecioCompra = form.PrecioCompra,
                    Stock = form.Stock,
                    FechaCaducidad = form.FechaCaducidad,
                    Imagen = imagenUrl,
                    Estado = anterior.Estado
                };

                await s.ActualizarAsync(producto);

                return Results.Ok(producto);
            }))
            .RequireAuthorization("SoloAdmin")
            .DisableAntiforgery();

        // Eliminar producto
        grupo.MapDelete("/{id:int}", (
            int id, ProductoServicio s) =>
            Respuestas.Manejar(async () =>
            {
                await s.EliminarAsync(id);
                return Results.NoContent();
            }))
            .RequireAuthorization("SoloAdmin");
    }
}
