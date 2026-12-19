
using Microsoft.AspNetCore.Http;

namespace RestApi.Entidades;

public class PlatoForm
{
    public string Nombre { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public decimal Precio { get; set; }
    public int CategoriaId { get; set; }

    // IFormFile representa el archivo que llega desde Angular.
    public IFormFile? Imagen { get; set; }
}

// ¿Por qué no utilizamos directamente la entidad Producto?
// Porque nuestra entidad representa los datos que manejamos en la base de datos,
// mientras que el formulario representa los datos que recibimos desde el frontend(visualstudiocode).
// * Producto: es la entidad que representa los productos que guardamos en nuestra base de datos.
//* ProductoForm: es un DTO que utilizamos para recibir información desde Angular, incluyendo la imagen.
public class ProductoForm
{
    public string Nombre { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public int CategoriaId { get; set; }
    public string UnidadMedida { get; set; } = "";
    public decimal PrecioCompra { get; set; }
    public int Stock { get; set; }
    public DateTime? FechaCaducidad { get; set; }
    // Nuevo campo para recibir el estado desde Angular.
    public bool Estado { get; set; } = true;

    // IFormFile representa el archivo que llega desde Angular.
    public IFormFile? Imagen { get; set; }
}

