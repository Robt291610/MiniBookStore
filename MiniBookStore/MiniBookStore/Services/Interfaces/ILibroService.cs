using MiniBookStore.Models;

namespace MiniBookStore.Services.Interfaces
{
    public interface ILibroService : IGenericService<Libro>
    {
        Task<IEnumerable<Libro>> GetByEditorialAsync(string editorial);
        Task<IEnumerable<Libro>> GetByPrecioRangoAsync(decimal precioMin, decimal precioMax);
        Task<IEnumerable<Libro>> GetLibrosDisponiblesAsync();
        Task<bool> ActualizarStockAsync(int idLibro, int cantidad);
    }
}

