using MiniBookStore.Models;

namespace MiniBookStore.Services.Interfaces
{
    public interface IDireccionEnvioService : IGenericService<DireccionEnvio>
    {
        Task<IEnumerable<DireccionEnvio>> GetDireccionesByPedidoAsync(int idPedido);
        Task<DireccionEnvio?> GetDireccionActivaByPedidoAsync(int idPedido);
        Task<bool> ValidarDireccionAsync(DireccionEnvio direccion);
    }
}