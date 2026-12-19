
namespace RestApi.Entidades
{
    public class Pedido
    {
        public int Id { get; set; }
        public int MesaId { get; set; }
        public DateTime Fecha { get; set; }
        public string Estado { get; set; } = "Pendiente";

        // 19/12/2026: guarda la nota que el cliente deja para cocina.
        public string? Observacion { get; set; }

        public Mesa? Mesa { get; set; }
        public List<DetallePedido> Detalles { get; set; } = [];
    }
}
