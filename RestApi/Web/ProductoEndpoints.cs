using RestApi.Entidades;
using RestApi.Negocio;

namespace RestApi.Web;

public static class ProductoEndpoints
{
    public static void MapProductoEndpoints(this WebApplication app)
    {
        var grupo = app.MapGroup("/productos");

        // Obtener todos los productos
        grupo.MapGet("/", async (ProductoServicio s) =>
            Results.Ok(await s.ObtenerTodosAsync()));

        // Obtener un producto por su ID
        grupo.MapGet("/{id:int}", (int id, ProductoServicio s) =>
            Respuestas.Manejar(async () =>
                Results.Ok(await s.ObtenerPorIdAsync(id))));

        // Registrar un producto
        grupo.MapPost("/", (Productos p, ProductoServicio s) =>
            Respuestas.Manejar(async () =>
            {
                p.Id = await s.AgregarAsync(p);
                return Results.Created($"/productos/{p.Id}", p);
            })).RequireAuthorization("SoloAdmin");

        // Actualizar un producto
        grupo.MapPut("/{id:int}", (int id, Productos p, ProductoServicio s) =>
            Respuestas.Manejar(async () =>
            {
                p.Id = id;
                await s.ActualizarAsync(p);
                return Results.Ok(p);
            })).RequireAuthorization("SoloAdmin");

        // Eliminar un producto (eliminación lógica)
        grupo.MapDelete("/{id:int}", (int id, ProductoServicio s) =>
            Respuestas.Manejar(async () =>
            {
                await s.EliminarAsync(id);
                return Results.NoContent(); // 204
            })).RequireAuthorization("SoloAdmin");
    }
}

