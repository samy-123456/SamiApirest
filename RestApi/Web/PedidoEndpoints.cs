using RestApi.Entidades;
using RestApi.Negocio;

namespace RestApi.Web;

public static class PedidoEndpoints
{
    public static void MapPedidoEndpoints(
        this IEndpointRouteBuilder app)
    {
        // Crear nuevo pedido - SIN AUTORIZACIÓN (disponible públicamente)
        app.MapPost("/pedidos", (NuevoPedido nuevoPedido, PedidoServicio s) =>
            Respuestas.Manejar(async () =>
            {
                // 19/12/2026: el servicio valida la mesa y prepara el total.
                var pedido = await s.CrearAsync(nuevoPedido);
                return Results.Created($"/pedidos/{pedido.Id}", pedido);
            }))
            .WithName("CrearPedido")
            .WithOpenApi()
            .AllowAnonymous();

        // Resto de endpoints con autorización
        var gAuth = app.MapGroup("/pedidos")
                       .RequireAuthorization("Personal");

        // Obtener todos los pedidos
        gAuth.MapGet("", async (PedidoServicio s) =>
            Results.Ok(await s.ListarAsync()))
            .WithName("ListarPedidos")
            .WithOpenApi();

        // Obtener pedidos activos (Pendiente, Preparando, Listo)
        gAuth.MapGet("/activos", async (PedidoServicio s) =>
            Results.Ok(await s.ObtenerActivosAsync()))
            .WithName("ObtenerActivos")
            .WithOpenApi();

        // Obtener pedido por ID
        gAuth.MapGet("/{id:int}", (int id, PedidoServicio s) =>
            Respuestas.Manejar(async () =>
                Results.Ok(await s.ObtenerAsync(id))))
            .WithName("ObtenerPedido")
            .WithOpenApi();

        // Obtener pedidos por mesa
        gAuth.MapGet("/mesa/{mesaId:int}", async (int mesaId, PedidoServicio s) =>
            Results.Ok(await s.ObtenerPorMesaAsync(mesaId)))
            .WithName("ObtenerPorMesa")
            .WithOpenApi();

        // Avanzar estado del pedido (Pendiente -> Preparando -> Listo -> Entregado)
        gAuth.MapPatch("/{id:int}/avanzar", (int id, PedidoServicio s) =>
            Respuestas.Manejar(async () =>
            {
                await s.AvanzarAsync(id);
                var pedido = await s.ObtenerAsync(id);
                return Results.Ok(pedido);
            }))
            .RequireAuthorization("CocinaOAdmin")
            .WithName("AvanzarEstado")
            .WithOpenApi();

        // Actualizar estado del pedido (admin)
        gAuth.MapPut("/{id:int}", (int id, Pedido p, PedidoServicio s) =>
            Respuestas.Manejar(async () =>
            {
                p.Id = id;
                await s.ActualizarAsync(p);
                return Results.Ok(p);
            }))
            .RequireAuthorization("SoloAdmin")
            .WithName("ActualizarPedido")
            .WithOpenApi();

        // Eliminar pedido
        gAuth.MapDelete("/{id:int}", (int id, PedidoServicio s) =>
            Respuestas.Manejar(async () =>
            {
                await s.EliminarAsync(id);
                return Results.NoContent();
            }))
            .RequireAuthorization("SoloAdmin")
            .WithName("EliminarPedido")
            .WithOpenApi();
    }
}
