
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

        // Registrar producto
        grupo.MapPost("/", (
            [FromForm] ProductoForm form,
            ProductoServicio s,
            ImagenCloudinaryServicio imagenes) =>
            Respuestas.Manejar(async () =>
            {
                // La imagen es opcional.
                string? imagenUrl = null;

                if (form.Imagen is { Length: > 0 })
                {
                    imagenUrl = await imagenes.SubirAsync(
                        form.Imagen, "productos");
                }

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

                // Registrar en la base de datos.
                producto.Id = await s.AgregarAsync(producto);

                return Results.Created(
                    $"/productos/{producto.Id}", producto);
            }))
            .RequireAuthorization("SoloAdmin")
            .DisableAntiforgery();

        // Actualizar producto
        grupo.MapPut("/{id:int}", (
            int id,
            [FromForm] ProductoForm form,
            ProductoServicio s,
            ImagenCloudinaryServicio imagenes) =>
            Respuestas.Manejar(async () =>
            {
                var anterior = await s.ObtenerPorIdAsync(id);

                // Si no se selecciona una imagen nueva,
                // se conserva la imagen anterior.
                var imagenUrl = anterior.Imagen;

                if (form.Imagen is { Length: > 0 })
                {
                    imagenUrl = await imagenes.SubirAsync(
                        form.Imagen, "productos");
                }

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
