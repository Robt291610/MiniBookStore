using MiniBookStore.Models;

namespace MiniBookStore.Services.Interfaces
{
    public interface IDetallePedidoService : IGenericService<DetallePedido>
    {
        Task<IEnumerable<DetallePedido>> GetDetallesByPedidoAsync(int idPedido);
        Task<IEnumerable<DetallePedido>> GetDetallesByLibroAsync(int idLibro);
        Task<decimal> CalcularSubtotalAsync(int idDetalle);
        Task<bool> AplicarDescuentoAsync(int idDetalle, string codigoDescuento);
    }
}