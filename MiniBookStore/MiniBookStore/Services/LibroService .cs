using MiniBookStore.Models;
using MiniBookStore.Repository;
using MiniBookStore.Services.Interfaces;

namespace MiniBookStore.Services
{
    public class LibroService : ILibroService
    {
        private readonly IGenericRepository<Libro> _libroRepository;

        public LibroService(IGenericRepository<Libro> libroRepository)
        {
            _libroRepository = libroRepository;
        }

        public async Task<IEnumerable<Libro>> GetAllAsync()
        {
            return await _libroRepository.GetAllAsync();
        }

        public async Task<Libro?> GetByIdAsync(int id)
        {
            return await _libroRepository.GetByIdAsync(id);
        }

        public async Task<bool> CreateAsync(Libro entity)
        {
            try
            {
                await _libroRepository.AddAsync(entity);
                await _libroRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateAsync(Libro entity)
        {
            try
            {
                await _libroRepository.UpdateAsync(entity);
                await _libroRepository.SaveChangesAsync();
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
                var libro = await _libroRepository.GetByIdAsync(id);
                if (libro == null) return false;

                await _libroRepository.DeleteAsync(libro);
                await _libroRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<IEnumerable<Libro>> GetByEditorialAsync(string editorial)
        {
            return await _libroRepository.FindAsync(l => l.Editorial == editorial);
        }

        public async Task<IEnumerable<Libro>> GetByPrecioRangoAsync(decimal precioMin, decimal precioMax)
        {
            return await _libroRepository.FindAsync(l => l.Precio >= precioMin && l.Precio <= precioMax);
        }

        public async Task<IEnumerable<Libro>> GetLibrosDisponiblesAsync()
        {
            return await _libroRepository.FindAsync(l => l.Stock > 0);
        }

        public async Task<bool> ActualizarStockAsync(int idLibro, int cantidad)
        {
            try
            {
                var libro = await _libroRepository.GetByIdAsync(idLibro);
                if (libro == null) return false;

                libro.Stock += cantidad;
                await _libroRepository.UpdateAsync(libro);
                await _libroRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}