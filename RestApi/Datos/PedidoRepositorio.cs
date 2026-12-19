using Microsoft.EntityFrameworkCore;
using RestApi.Entidades;

namespace RestApi.Datos;

public class PedidoRepositorio(RestauranteContext db)
 : IPedidoRepositorio
{
    public Task<List<Pedido>> ObtenerTodasAsync() =>
        // 19/12/2026: trae la mesa y los platos para el panel de cocina.
        db.Pedidos.IgnoreQueryFilters().AsNoTracking()
          .Include(p => p.Mesa).Include(p => p.Detalles).ThenInclude(d => d.Plato)
          .OrderByDescending(p => p.Fecha).ToListAsync();

    public Task<Pedido?> ObtenerPorIdAsync(int id) =>
        // 19/12/2026: incluye los datos que necesita el detalle del pedido.
        db.Pedidos.IgnoreQueryFilters().Include(p => p.Mesa)
                  .Include(p => p.Detalles).ThenInclude(d => d.Plato)
                  .FirstOrDefaultAsync(p => p.Id == id);

    public Task<List<Pedido>> ObtenerPorMesaAsync(int mesaId) =>
        // 19/12/2026: incluye los datos del pedido filtrado por mesa.
        db.Pedidos.IgnoreQueryFilters().AsNoTracking().Include(p => p.Mesa)
          .Include(p => p.Detalles).ThenInclude(d => d.Plato)
                  .Where(p => p.MesaId == mesaId)
                  .OrderByDescending(p => p.Fecha)
                  .ToListAsync();

    public async Task<int> AgregarAsync(Pedido p)
    {
        p.Id = 0;
        db.Pedidos.Add(p);
        await db.SaveChangesAsync();
        return p.Id;
    }

    public async Task<bool> ActualizarAsync(Pedido p)
    {
        var actual = await db.Pedidos.FindAsync(p.Id);
        if (actual is null) return false;
        actual.Estado = p.Estado;
        actual.Fecha = p.Fecha;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var pedido = await db.Pedidos.FindAsync(id);
        if (pedido is null) return false;
        db.Pedidos.Remove(pedido);
        await db.SaveChangesAsync();
        return true;
    }
}
