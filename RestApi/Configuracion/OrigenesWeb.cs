namespace RestApi.Configuracion;

public static class OrigenesWeb
{
    // 19/12/2026: solo permite direcciones concretas del restaurante.
    public static string[] Listar(IConfiguration config)
    {
        var origenes = new List<string> { "http://localhost:4200", "https://apetecible.netlify.app" };
        var direcciones = config.GetSection("App:AllowedOrigins").Get<string[]>() ?? [];
        foreach (var valor in direcciones.Append(config["App:UrlMenu"]))
        {
            if (Uri.TryCreate(valor, UriKind.Absolute, out var uri) &&
                (uri.Scheme == "https" || uri.Scheme == "http") &&
                uri.UserInfo.Length == 0 && !uri.Host.Contains('*'))
                origenes.Add(uri.GetLeftPart(UriPartial.Authority));
        }
        return origenes.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
    }

    public static bool Permitido(string? origen, IConfiguration config)
    {
        if (!Uri.TryCreate(origen, UriKind.Absolute, out var uri) ||
            uri.UserInfo.Length != 0 || uri.AbsolutePath != "/" ||
            uri.Query.Length != 0 || uri.Fragment.Length != 0)
            return false;
        return Listar(config).Contains(uri.GetLeftPart(UriPartial.Authority),
            StringComparer.OrdinalIgnoreCase);
    }
}
