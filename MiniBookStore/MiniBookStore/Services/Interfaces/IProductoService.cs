using MiniBookStore.Models;

namespace MiniBookStore.Services.Interfaces
{
    public interface IProductoService : IGenericService<Producto>
    {
        Task<IEnumerable<Producto>> GetProductosByCategoriaAsync(int idCategoria);
        Task<IEnumerable<Producto>> GetProductosDisponiblesAsync();
        Task<bool> ActualizarStockAsync(int idProducto, int cantidad);
    }
}