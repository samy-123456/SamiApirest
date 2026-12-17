namespace RestApi.Entidades
{
    public class Plato
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";

        public string Descripcion { get; set; } = "";
        public decimal Precio { get; set; }

        public int Disponible { get; set; }
        public int CategoriaId { get; set; }

        public string Categoria { get; set; } = "";

        //string? Imagen representa la URL que guardaremos en MySQL.
        // URL de la imagen almacenada en Cloudinary
        public string? Imagen { get; set; }
    }
}
