using MiniBookStore.Models;

namespace MiniBookStore.Services.Interfaces
{
    public interface IPagoService : IGenericService<Pago>
    {
        Task<IEnumerable<Pago>> GetPagosByPedidoAsync(int idPedido);
        Task<IEnumerable<Pago>> GetPagosByEstadoAsync(string estado);
        Task<bool> ProcesarPagoAsync(int idPedido, string metodoPago, decimal monto);
        Task<bool> ConfirmarPagoAsync(int idPago);
        Task<bool> RechazarPagoAsync(int idPago);
    }
}