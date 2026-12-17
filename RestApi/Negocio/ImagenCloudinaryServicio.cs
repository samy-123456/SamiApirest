using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.Extensions.Options;
using RestApi.Configuracion;
namespace RestApi.Negocio;

public class ImagenCloudinaryServicio
{
    private readonly Cloudinary _cloudinary;

    public ImagenCloudinaryServicio(
        IOptions<CloudinarySettings> options)
    {
        var cfg = options.Value;

        if (string.IsNullOrWhiteSpace(cfg.CloudName) ||
            string.IsNullOrWhiteSpace(cfg.ApiKey) ||
            string.IsNullOrWhiteSpace(cfg.ApiSecret))
        {
            throw new InvalidOperationException(
                "Falta configurar las credenciales de Cloudinary.");
        }

        var account = new Account(
            cfg.CloudName,
            cfg.ApiKey,
            cfg.ApiSecret
        );

        _cloudinary = new Cloudinary(account);
    }

    public async Task<string> SubirAsync(
        IFormFile archivo,
        string carpeta)
    {
        if (archivo is null || archivo.Length == 0)
            throw new ArgumentException(
                "Debes seleccionar una imagen.");

        if (archivo.Length > 5 * 1024 * 1024)
            throw new ArgumentException(
                "La imagen no puede superar los 5 MB.");

        var tiposPermitidos = new[]
        {
            "image/jpeg",
            "image/png",
            "image/webp"
        };

        if (!tiposPermitidos.Contains(
            archivo.ContentType.ToLowerInvariant()))
        {
            throw new ArgumentException(
                "Formato no permitido. Usa JPG, PNG o WEBP.");
        }

        await using var stream = archivo.OpenReadStream();

        var parametros = new ImageUploadParams
        {
            File = new FileDescription(
                archivo.FileName,
                stream
            ),

            Folder = $"restaurante/{carpeta}",

            Transformation = new Transformation()
                .Width(1200)
                .Height(1200)
                .Crop("limit")
                .Quality("auto")
                .FetchFormat("auto")
        };

        var resultado = await _cloudinary.UploadAsync(parametros);

        if (resultado.Error is not null ||
            string.IsNullOrWhiteSpace(
                resultado.SecureUrl?.ToString()))
        {
            throw new InvalidOperationException(
                "No se pudo subir la imagen a Cloudinary.");
        }

        return resultado.SecureUrl.ToString();
    }
}

