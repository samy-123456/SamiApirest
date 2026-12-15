namespace RestApi.Entidades
{
    public class Productos
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = "";

        public string Descripcion { get; set; } = "";

        public int CategoriaId { get; set; }

        public string Categoria { get; set; } = "";

        public string UnidadMedida { get; set; } = "";

        public decimal PrecioCompra { get; set; }

        public int Stock { get; set; }

        public DateTime? FechaCaducidad { get; set; }

        public bool Estado { get; set; }
    }
}
