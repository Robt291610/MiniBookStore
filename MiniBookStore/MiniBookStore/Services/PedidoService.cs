using MiniBookStore.Models;
using MiniBookStore.Repository;
using MiniBookStore.Services.Interfaces;

namespace MiniBookStore.Services
{
    public class PedidoService : IPedidoService
    {
        private readonly IGenericRepository<Pedido> _pedidoRepository;
        private readonly IGenericRepository<DetallePedido> _detalleRepository;

        public PedidoService(
            IGenericRepository<Pedido> pedidoRepository,
            IGenericRepository<DetallePedido> detalleRepository)
        {
            _pedidoRepository = pedidoRepository;
            _detalleRepository = detalleRepository;
        }

        public async Task<IEnumerable<Pedido>> GetAllAsync()
        {
            return await _pedidoRepository.GetAllAsync();
        }

        public async Task<Pedido?> GetByIdAsync(int id)
        {
            return await _pedidoRepository.GetByIdAsync(id);
        }

        public async Task<bool> CreateAsync(Pedido entity)
        {
            try
            {
                entity.FechaPedido = DateTime.Now;
                entity.Estado = "Pendiente";
                await _pedidoRepository.AddAsync(entity);
                await _pedidoRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateAsync(Pedido entity)
        {
            try
            {
                await _pedidoRepository.UpdateAsync(entity);
                await _pedidoRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var pedido = await _pedidoRepository.GetByIdAsync(id);
                if (pedido == null) return false;

                await _pedidoRepository.DeleteAsync(pedido);
                await _pedidoRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<IEnumerable<Pedido>> GetPedidosByUsuarioAsync(int idUsuario)
        {
            return await _pedidoRepository.FindAsync(p => p.IdUsuario == idUsuario);
        }

        public async Task<IEnumerable<Pedido>> GetPedidosByEstadoAsync(string estado)
        {
            return await _pedidoRepository.FindAsync(p => p.Estado == estado);
        }

        public async Task<bool> CambiarEstadoAsync(int idPedido, string nuevoEstado)
        {
            try
            {
                var pedido = await _pedidoRepository.GetByIdAsync(idPedido);
                if (pedido == null) return false;

                pedido.Estado = nuevoEstado;
                await _pedidoRepository.UpdateAsync(pedido);
                await _pedidoRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<decimal> CalcularTotalPedidoAsync(int idPedido)
        {
            var detalles = await _detalleRepository.FindAsync(d => d.IdPedido == idPedido);
            return detalles.Sum(d => d.PrecioUnitario * d.Cantidad);
        }

        public async Task<IEnumerable<DetallePedido>> GetDetallesPedidoAsync(int idPedido)
        {
            return await _detalleRepository.FindAsync(d => d.IdPedido == idPedido);
        }
    }
}