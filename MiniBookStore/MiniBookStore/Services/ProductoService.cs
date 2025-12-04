using MiniBookStore.Models;
using MiniBookStore.Repository;
using MiniBookStore.Services.Interfaces;

namespace MiniBookStore.Services
{
    public class ProductoService : IProductoService
    {
        private readonly IGenericRepository<Producto> _productoRepository;

        public ProductoService(IGenericRepository<Producto> productoRepository)
        {
            _productoRepository = productoRepository;
        }

        public async Task<IEnumerable<Producto>> GetAllAsync()
        {
            return await _productoRepository.GetAllAsync();
        }

        public async Task<Producto?> GetByIdAsync(int id)
        {
            return await _productoRepository.GetByIdAsync(id);
        }

        public async Task<bool> CreateAsync(Producto entity)
        {
            try
            {
                await _productoRepository.AddAsync(entity);
                await _productoRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateAsync(Producto entity)
        {
            try
            {
                await _productoRepository.UpdateAsync(entity);
                await _productoRepository.SaveChangesAsync();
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
                var producto = await _productoRepository.GetByIdAsync(id);
                if (producto == null) return false;

                await _productoRepository.DeleteAsync(producto);
                await _productoRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<IEnumerable<Producto>> GetProductosByCategoriaAsync(int idCategoria)
        {
            return await _productoRepository.FindAsync(p => p.IdCategoria == idCategoria);
        }

        public async Task<IEnumerable<Producto>> GetProductosDisponiblesAsync()
        {
            return await _productoRepository.FindAsync(p => p.Stock > 0);
        }

        public async Task<bool> ActualizarStockAsync(int idProducto, int cantidad)
        {
            try
            {
                var producto = await _productoRepository.GetByIdAsync(idProducto);
                if (producto == null) return false;

                producto.Stock += cantidad;
                await _productoRepository.UpdateAsync(producto);
                await _productoRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}