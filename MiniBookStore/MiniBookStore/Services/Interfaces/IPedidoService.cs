using MiniBookStore.Models;

namespace MiniBookStore.Services.Interfaces
{
    public interface IPedidoService : IGenericService<Pedido>
    {
        Task<IEnumerable<Pedido>> GetPedidosByUsuarioAsync(int idUsuario);
        Task<IEnumerable<Pedido>> GetPedidosByEstadoAsync(string estado);
        Task<bool> CambiarEstadoAsync(int idPedido, string nuevoEstado);
        Task<decimal> CalcularTotalPedidoAsync(int idPedido);
        Task<IEnumerable<DetallePedido>> GetDetallesPedidoAsync(int idPedido);
    }
}
