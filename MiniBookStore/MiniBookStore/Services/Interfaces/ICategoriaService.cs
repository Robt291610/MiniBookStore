using MiniBookStore.Models;

namespace MiniBookStore.Services.Interfaces
{
    public interface ICategoriaService : IGenericService<Categoria>
    {
        Task<Categoria?> GetByNombreAsync(string nombre);
        Task<IEnumerable<Libro>> GetLibrosByCategoriaAsync(int idCategoria);
    }
}
