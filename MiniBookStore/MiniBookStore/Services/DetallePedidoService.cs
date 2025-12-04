using MiniBookStore.Models;
using MiniBookStore.Repository;
using MiniBookStore.Services.Interfaces;

namespace MiniBookStore.Services
{
    public class DetallePedidoService : IDetallePedidoService
    {
        private readonly IGenericRepository<DetallePedido> _detalleRepository;

        public DetallePedidoService(IGenericRepository<DetallePedido> detalleRepository)
        {
            _detalleRepository = detalleRepository;
        }

        public async Task<IEnumerable<DetallePedido>> GetAllAsync()
        {
            return await _detalleRepository.GetAllAsync();
        }

        public async Task<DetallePedido?> GetByIdAsync(int id)
        {
            return await _detalleRepository.GetByIdAsync(id);
        }

        public async Task<bool> CreateAsync(DetallePedido entity)
        {
            try
            {
                await _detalleRepository.AddAsync(entity);
                await _detalleRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateAsync(DetallePedido entity)
        {
            try
            {
                await _detalleRepository.UpdateAsync(entity);
                await _detalleRepository.SaveChangesAsync();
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
                var detalle = await _detalleRepository.GetByIdAsync(id);
                if (detalle == null) return false;

                await _detalleRepository.DeleteAsync(detalle);
                await _detalleRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<IEnumerable<DetallePedido>> GetDetallesByPedidoAsync(int idPedido)
        {
            return await _detalleRepository.FindAsync(d => d.IdPedido == idPedido);
        }

        public async Task<IEnumerable<DetallePedido>> GetDetallesByLibroAsync(int idLibro)
        {
            return await _detalleRepository.FindAsync(d => d.IdLibro == idLibro);
        }

        public async Task<decimal> CalcularSubtotalAsync(int idDetalle)
        {
            var detalle = await _detalleRepository.GetByIdAsync(idDetalle);
            if (detalle == null) return 0;

            return detalle.PrecioUnitario * detalle.Cantidad;
        }

        public async Task<bool> AplicarDescuentoAsync(int idDetalle, string codigoDescuento)
        {
            try
            {
                var detalle = await _detalleRepository.GetByIdAsync(idDetalle);
                if (detalle == null) return false;

                detalle.CodigoDescuento = codigoDescuento;
                // Aquí podrías implementar la lógica para calcular el descuento
                await _detalleRepository.UpdateAsync(detalle);
                await _detalleRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
