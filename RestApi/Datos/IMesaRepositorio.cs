namespace RestApi.Datos;
using RestApi.Entidades;

public interface IMesaRepositorio
    {
    public Task<List<Mesa>> ObtenerTodasAsync();
    public Task<Mesa?> ObtenerPorIdAsync(int id);
    // 19/12/2026: busca la mesa usando el número del QR.
    Task<Mesa?> ObtenerPorNumeroAsync(int numero);
    // 19/12/2026: guarda el enlace nuevo sin cambiar el número de mesa.
    Task GuardarUrlQrAsync(Mesa mesa);
    public Task<bool> ExisteNumeroAsync(int numero, int idExcluir);
    public Task<int> AgregarAsync(Mesa m);
    public Task<bool> ActualizarAsync(Mesa m);
    public Task<bool> EliminarAsync(int id);


}

