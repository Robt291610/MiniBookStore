using MiniBookStore.Models;

namespace MiniBookStore.Services.Interfaces
{
    public interface IDevolucionService : IGenericService<Devolucion>
    {
        Task<IEnumerable<Devolucion>> GetDevolucionesByPedidoAsync(int idPedido);
        Task<bool> SolicitarDevolucionAsync(int idPedido, string motivo);
        Task<bool> AprobarDevolucionAsync(int idDevolucion);
        Task<bool> ProcesarReembolsoAsync(int idDevolucion);
        Task<string> GenerarCodigoDevolucionAsync();
    }
}