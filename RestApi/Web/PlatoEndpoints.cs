
using Microsoft.AspNetCore.Mvc;
using RestApi.Entidades;
using RestApi.Negocio;

namespace RestApi.Web;

public static class PlatoEndpoints
{
    public static void MapPlatoEndpoints(this WebApplication app)
    {
        var grupo = app.MapGroup("/platos");

        // Consultar todos los platos
        grupo.MapGet("/", async (PlatoServicio s) =>
            Results.Ok(await s.ObtenerTodosAsync()));

        // Consultar plato por ID
        grupo.MapGet("/{id:int}", (
            int id, PlatoServicio s) =>
            Respuestas.Manejar(async () =>
                Results.Ok(await s.ObtenerPorIdAsync(id))));

        // Registrar plato
        grupo.MapPost("/", (
            [FromForm] PlatoForm form,
            PlatoServicio s,
            ImagenCloudinaryServicio imagenes) =>
            Respuestas.Manejar(async () =>
            {
                // La imagen es opcional.
                string? imagenUrl = null;

                if (form.Imagen is { Length: > 0 })
                {
                    imagenUrl = await imagenes.SubirAsync(
                        form.Imagen, "platos");
                }

                var plato = new Plato
                {
                    Nombre = form.Nombre,
                    Descripcion = form.Descripcion,
                    Precio = form.Precio,
                    CategoriaId = form.CategoriaId,
                    Imagen = imagenUrl,
                    Disponible = 1
                };

                // Registrar en la base de datos.
                plato.Id = await s.AgregarAsync(plato);

                return Results.Created(
                    $"/platos/{plato.Id}", plato);
            }))
            .RequireAuthorization("SoloAdmin")
            .DisableAntiforgery();

        // Actualizar plato
        grupo.MapPut("/{id:int}", (
            int id,
            [FromForm] PlatoForm form,
            PlatoServicio s,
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
                        form.Imagen, "platos");
                }

                var plato = new Plato
                {
                    Id = id,
                    Nombre = form.Nombre,
                    Descripcion = form.Descripcion,
                    Precio = form.Precio,
                    CategoriaId = form.CategoriaId,
                    Imagen = imagenUrl,
                    Disponible = anterior.Disponible
                };

                await s.ActualizarAsync(plato);

                return Results.Ok(plato);
            }))
            .RequireAuthorization("SoloAdmin")
            .DisableAntiforgery();

        // Eliminar plato
        grupo.MapDelete("/{id:int}", (
            int id, PlatoServicio s) =>
            Respuestas.Manejar(async () =>
            {
                await s.EliminarAsync(id);
                return Results.NoContent();
            }))
            .RequireAuthorization("SoloAdmin");
    }
}
    