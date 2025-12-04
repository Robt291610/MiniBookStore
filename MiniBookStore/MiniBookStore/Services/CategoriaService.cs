using MiniBookStore.Models;
using MiniBookStore.Repository;
using MiniBookStore.Services.Interfaces;

namespace MiniBookStore.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly IGenericRepository<Categoria> _categoriaRepository;
        private readonly IGenericRepository<Libro> _libroRepository;

        public CategoriaService(
            IGenericRepository<Categoria> categoriaRepository,
            IGenericRepository<Libro> libroRepository)
        {
            _categoriaRepository = categoriaRepository;
            _libroRepository = libroRepository;
        }

        public async Task<IEnumerable<Categoria>> GetAllAsync()
        {
            return await _categoriaRepository.GetAllAsync();
        }

        public async Task<Categoria?> GetByIdAsync(int id)
        {
            return await _categoriaRepository.GetByIdAsync(id);
        }

        public async Task<bool> CreateAsync(Categoria entity)
        {
            try
            {
                await _categoriaRepository.AddAsync(entity);
                await _categoriaRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateAsync(Categoria entity)
        {
            try
            {
                await _categoriaRepository.UpdateAsync(entity);
                await _categoriaRepository.SaveChangesAsync();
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
                var categoria = await _categoriaRepository.GetByIdAsync(id);
                if (categoria == null) return false;

                await _categoriaRepository.DeleteAsync(categoria);
                await _categoriaRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<Categoria?> GetByNombreAsync(string nombre)
        {
            var categorias = await _categoriaRepository.FindAsync(c => c.Nombre == nombre);
            return categorias.FirstOrDefault();
        }

        public async Task<IEnumerable<Libro>> GetLibrosByCategoriaAsync(int idCategoria)
        {
            return await _libroRepository.FindAsync(l => l.IdCategoria == idCategoria);
        }
    }
}