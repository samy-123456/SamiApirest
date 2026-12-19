using QRCoder;
using RestApi.Configuracion;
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
        // 19/12/2026: el panel envía su dirección al crear o renovar el QR.
        g.MapPost("/{id:int}/qr", (int id, string? origen, bool? renovar,
            HttpRequest solicitud, MesaServicio s, IConfiguration cfg) =>
            Respuestas.Manejar(async () =>
            {
                var encabezado = solicitud.Headers.Origin.ToString();
                var candidato = string.IsNullOrWhiteSpace(encabezado) ? origen : encabezado;
                if (string.IsNullOrWhiteSpace(candidato) &&
                    Uri.TryCreate(cfg["App:UrlMenu"], UriKind.Absolute, out var configurada))
                    candidato = configurada.GetLeftPart(UriPartial.Authority);
                if (!OrigenesWeb.Permitido(candidato, cfg))
                    throw new ArgumentException("La dirección del panel no está autorizada.");
                var mesa = await s.ObtenerAsync(id);
                var url = await s.PrepararQrAsync(id, candidato!, renovar == true);
                return CrearImagenQr(url, mesa.Numero);
            }));

        // 19/12/2026: permite volver a descargar el QR guardado.
        g.MapGet("/{id:int}/qr", (int id, MesaServicio s) =>
            Respuestas.Manejar(async () =>
            {
                var mesa = await s.ObtenerAsync(id);
                if (string.IsNullOrWhiteSpace(mesa.UrlQr))
                    throw new InvalidOperationException("Crea primero el QR desde el panel.");
                return CrearImagenQr(mesa.UrlQr, mesa.Numero);
            }));
    }

    // 19/12/2026: convierte el enlace guardado en una imagen descargable.
    private static IResult CrearImagenQr(string url, int numero)
    {
        using var gen = new QRCodeGenerator();
        using var datos = gen.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
        var png = new PngByteQRCode(datos).GetGraphic(10);
        return Results.File(png, "image/png", $"mesa-{numero}.png");
    }
}
