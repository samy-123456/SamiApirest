
using Microsoft.AspNetCore.Mvc;
using Microsoft.Win32;
using RestApi.Entidades;
using RestApi.Negocio;
using System.Drawing;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RestApi.Web;

public static class PlatoEndpoints
{
    public static void MapPlatoEndpoints(this WebApplication app)
    {
        var grupo = app.MapGroup("/platos");

        // Consultar todos los platos
        grupo.MapGet("/", async (PlatoServicio s) =>
            Results.Ok(await s.ObtenerTodosAsync()));

        // Consultar plato por ID
        grupo.MapGet("/{id:int}", (int id, PlatoServicio s) =>
            Respuestas.Manejar(async () =>
                Results.Ok(await s.ObtenerPorIdAsync(id))));

        // ***********============= Registrar plato con imagen ==========*************
        // Angular envía los datos y la imagen, el backend verifica que exista una fotografía,
        // Cloudinary la almacena y devuelve su URL,
        // y finalmente el backend prepara el plato con todos sus datos para guardarlo en la base de datos.

        /// ============== DETALLE ============
        /// - [FromForm] PlatoForm form: recibe los datos del plato y la imagen enviada desde Angular.
        // PlatoServicio s: permite realizar las operaciones necesarias para registrar el plato.
        // ImagenCloudinaryServicio imagenes: permite comunicarse con Cloudinary para subir imágenes.
       /// *if (form.Imagen is null): comprueba que el usuario haya seleccionado una imagen; si no, muestra un error.
  // imagenes.SubirAsync(form.Imagen, "platos"): sube la imagen a Cloudinary, dentro de la carpeta llamada platos,y devuelve su URL.
      /// *var plato = new Plato: crea un nuevo objeto de tipo Plato.
     ///Nombre, Descripcion, Precio y CategoriaId: asignan los datos recibidos desde Angular.
     ///Imagen = imagenUrl: guarda en el objeto la URL de la imagen que devuelve Cloudinary.

        grupo.MapPost("/", async (
            [FromForm] PlatoForm form,
            PlatoServicio s,
            ImagenCloudinaryServicio imagenes) =>
            Respuestas.Manejar(async () =>
            {
                if (form.Imagen is null)
                    throw new ArgumentException(
                        "La imagen es obligatoria al registrar.");

                var imagenUrl = await imagenes.SubirAsync(
                    form.Imagen, "platos");

                var plato = new Plato
                {
                    Nombre = form.Nombre,
                    Descripcion = form.Descripcion,
                    Precio = form.Precio,
                    CategoriaId = form.CategoriaId,
                    Imagen = imagenUrl
                };



                plato.Id = await s.AgregarAsync(plato);

                return Results.Created(
                    $"/platos/{plato.Id}", plato);
            }))
            .RequireAuthorization("SoloAdmin")
            .DisableAntiforgery();



        // Actualizar plato
        grupo.MapPut("/{id:int}", async (
            int id,
            [FromForm] PlatoForm form,
            PlatoServicio s,
            ImagenCloudinaryServicio imagenes) =>
            Respuestas.Manejar(async () =>
            {
                var anterior = await s.ObtenerPorIdAsync(id);

                var imagenUrl = form.Imagen is null
                    ? anterior.Imagen
                    : await imagenes.SubirAsync(
                        form.Imagen, "platos");

                var plato = new Plato
                {
                    Id = id,
                    Nombre = form.Nombre,
                    Descripcion = form.Descripcion,
                    Precio = form.Precio,
                    CategoriaId = form.CategoriaId,
                    Imagen = imagenUrl
                };

                await s.ActualizarAsync(plato);

                return Results.Ok(plato);
            }))
            .RequireAuthorization("SoloAdmin")
            .DisableAntiforgery();

        // Eliminar plato
        grupo.MapDelete("/{id:int}", (
            int id, PlatoServicio s) =>
            Respuestas.Manejar(async () =>
            {
                await s.EliminarAsync(id);
                return Results.NoContent();
            }))
            .RequireAuthorization("SoloAdmin");
    }
}
