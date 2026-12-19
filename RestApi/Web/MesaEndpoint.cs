using QRCoder;
using RestApi.Datos;
using RestApi.Entidades;
using RestApi.Negocio;

namespace RestApi.Web;

    public static class MesaEndpoints
    {
     public static void MapMesaEndpoints(
      this IEndpointRouteBuilder app)
        {
            var g = app.MapGroup("/mesas").RequireAuthorization("SoloAdmin"); 

            // 19/12/2026: el cliente comprueba el número leído del QR.
            app.MapGet("/mesas/numero/{numero:int}", (int numero, IMesaRepositorio repo) =>
                Respuestas.Manejar(async () =>
                {
                    var mesa = await repo.ObtenerPorNumeroAsync(numero);
                    if (mesa is null) throw new KeyNotFoundException("La mesa no existe.");
                    return Results.Ok(new { mesa.Numero });
                }));

            g.MapGet("", async (MesaServicio s) =>
                Results.Ok(await s.ListarAsync()));

            g.MapGet("/{id:int}", (int id, MesaServicio s) =>
                Respuestas.Manejar(async () =>
                    Results.Ok(await s.ObtenerAsync(id))));

            g.MapPost("", (Mesa m, MesaServicio s) =>
                Respuestas.Manejar(async () =>
                {
                    // 19/12/2026: una mesa nueva siempre recibe su propio identificador.
                    m.Id = 0;
                    m.Id = await s.CrearAsync(m);
                    return Results.Created($"/mesas/{m.Id}", m);
                }));
            g.MapPut("/{id:int}", (int id, Mesa m, MesaServicio s) =>
                Respuestas.Manejar(async () =>
                {
                    m.Id = id;
                    await s.ActualizarAsync(m);
                    return Results.Ok(m);
                }));

            g.MapDelete("/{id:int}", (int id, MesaServicio s) =>
                Respuestas.Manejar(async () =>
                {
                    await s.EliminarAsync(id);
                    return Results.NoContent();
                }));
        g.MapGet("/{id:int}/qr", (int id, MesaServicio s, IConfiguration cfg) =>
    Respuestas.Manejar(async () =>
    {
        var mesa = await s.ObtenerAsync(id);            // 404 si no existe
        // 19/12/2026: el QR abre la carta configurada para el cliente.
        var menu = cfg["App:UrlMenu"];
        if (!Uri.TryCreate(menu, UriKind.Absolute, out var destino) ||
            (destino.Scheme != "https" && destino.Scheme != "http"))
            throw new InvalidOperationException("Configura App__UrlMenu con la dirección de la carta.");
        var enlace = new UriBuilder(destino);
        enlace.Query = "mesa=" + mesa.Numero;
        var url = enlace.Uri.AbsoluteUri;

        using var gen = new QRCodeGenerator();
        using var datos = gen.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
        var png = new PngByteQRCode(datos).GetGraphic(10);

        return Results.File(png, "image/png", $"mesa-{mesa.Numero}.png");
    }));
    }
}