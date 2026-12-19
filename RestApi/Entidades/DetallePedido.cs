namespace RestApi.Entidades
{
    public class DetallePedido
    {
        public int Id { get; set; }
        public int PedidoId { get; set; }
        public int PlatoId { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        // 19/12/2026: permite mostrar el nombre del plato en cocina.
        public Plato? Plato { get; set; }
    }
}
