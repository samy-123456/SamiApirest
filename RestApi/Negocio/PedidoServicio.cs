using RestApi.Datos;
using RestApi.Entidades;

namespace RestApi.Negocio;

public class PedidoServicio(IPedidoRepositorio repo, IMesaRepositorio mesas, IPlatoRepositorio platos)
{
    private static readonly string[] EstadosValidos = ["Pendiente", "Preparando", "Listo", "Finalizado", "Entregado", "Cancelado"];
    private static readonly string[] EstadosActivos = ["Pendiente", "Preparando", "Listo"];

    public async Task<List<PedidoDto>> ListarAsync() =>
        (await repo.ObtenerTodasAsync()).Select(p => ADto(p)).ToList();

    public async Task<List<PedidoDto>> ObtenerActivosAsync() =>
        (await repo.ObtenerTodasAsync()).Where(p => EstadosActivos.Contains(p.Estado)).Select(p => ADto(p)).ToList();

    public async Task<PedidoDto> ObtenerAsync(int id) =>
        ADto(await ObtenerEntidadAsync(id));

    private async Task<Pedido> ObtenerEntidadAsync(int id) =>
        await repo.ObtenerPorIdAsync(id) ?? throw new KeyNotFoundException($"No existe el pedido {id}.");

    public async Task<List<PedidoDto>> ObtenerPorMesaAsync(int mesaId) =>
        (await repo.ObtenerPorMesaAsync(mesaId)).Select(p => ADto(p)).ToList();

    // 19/12/2026: convierte el número del QR en la mesa real y toma los precios del menú.
    public async Task<PedidoDto> CrearAsync(NuevoPedido nuevo)
    {
        if (nuevo.MesaNumero <= 0) throw new ArgumentException("El número de mesa no es válido.");
        var mesa = await mesas.ObtenerPorNumeroAsync(nuevo.MesaNumero)
            ?? throw new KeyNotFoundException("La mesa no existe.");
        if (nuevo.Items is null || nuevo.Items.Count == 0 || nuevo.Items.Count > 100)
            throw new ArgumentException("Agrega entre 1 y 100 platos al pedido.");
        if (nuevo.Observacion?.Length > 200) throw new ArgumentException("La observación admite hasta 200 caracteres.");
        var pedido = new Pedido { MesaId = mesa.Id, Mesa = null, Fecha = DateTime.UtcNow,
            Estado = "Pendiente", Observacion = nuevo.Observacion?.Trim() };
        var nombres = new Dictionary<int, string>();
        foreach (var item in nuevo.Items)
        {
            if (item.PlatoId <= 0 || item.Cantidad is < 1 or > 100)
                throw new ArgumentException("Cada plato debe tener una cantidad entre 1 y 100.");
            var plato = await platos.ObtenerPorIdAsync(item.PlatoId)
                ?? throw new KeyNotFoundException($"El plato {item.PlatoId} no está disponible.");
            nombres[plato.Id] = plato.Nombre;
            pedido.Detalles.Add(new DetallePedido { PlatoId = plato.Id, Cantidad = item.Cantidad, PrecioUnitario = plato.Precio });
        }
        pedido.Id = await repo.AgregarAsync(pedido);
        pedido.Mesa = mesa;
        return ADto(pedido, nombres);
    }

    // 19/12/2026: cocina avanza el pedido hasta finalizarlo.
    public async Task AvanzarAsync(int id)
    {
        var pedido = await ObtenerEntidadAsync(id);
        pedido.Estado = pedido.Estado switch
        {
            "Pendiente" => "Preparando",
            "Preparando" => "Listo",
            "Listo" => "Finalizado",
            _ => throw new InvalidOperationException("Este pedido ya no se puede avanzar.")
        };
        await repo.ActualizarAsync(pedido);
    }

    public async Task ActualizarAsync(Pedido p)
    {
        if (!EstadosValidos.Contains(p.Estado)) throw new ArgumentException("Estado inválido.");
        if (!await repo.ActualizarAsync(p)) throw new KeyNotFoundException($"No existe el pedido {p.Id}.");
    }

    public async Task EliminarAsync(int id)
    {
        if (!await repo.EliminarAsync(id)) throw new KeyNotFoundException($"No existe el pedido {id}.");
    }

    // 19/12/2026: suma los precios guardados para mostrar el total correcto.
    private static PedidoDto ADto(Pedido p, Dictionary<int, string>? nombres = null)
    {
        var detalles = p.Detalles.Select(d => new DetallePedidoDto(d.PlatoId,
            nombres?.GetValueOrDefault(d.PlatoId) ?? d.Plato?.Nombre ?? $"Plato {d.PlatoId}",
            d.Cantidad, d.PrecioUnitario)).ToList();
        return new PedidoDto(p.Id, p.Mesa?.Numero ?? p.MesaId, p.Estado,
            detalles.Sum(d => d.Cantidad * d.PrecioUnitario), p.Fecha, p.Observacion, detalles);
    }
}
