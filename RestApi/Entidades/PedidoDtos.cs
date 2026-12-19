namespace RestApi.Entidades;

// 19/12/2026: el cliente envía el número de mesa y las cantidades elegidas.
public record ItemPedido(int PlatoId, int Cantidad);
public record NuevoPedido(int MesaNumero, string? Observacion, List<ItemPedido> Items);
public record DetallePedidoDto(int PlatoId, string Nombre, int Cantidad, decimal PrecioUnitario);
// 19/12/2026: devuelve el pedido con su total y los datos para cocina.
public record PedidoDto(int Id, int Mesa, string Estado, decimal Total,
    DateTime Fecha, string? Observacion, List<DetallePedidoDto> Detalles);
