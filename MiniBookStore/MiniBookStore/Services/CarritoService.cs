using MiniBookStore.Models;
using MiniBookStore.Repository;
using MiniBookStore.Services.Interfaces;

namespace MiniBookStore.Services
{
    public class CarritoService : ICarritoService
    {
        private readonly IGenericRepository<Carrito> _carritoRepository;
        private readonly IGenericRepository<Libro> _libroRepository;

        public CarritoService(
            IGenericRepository<Carrito> carritoRepository,
            IGenericRepository<Libro> libroRepository)
        {
            _carritoRepository = carritoRepository;
            _libroRepository = libroRepository;
        }

        public async Task<IEnumerable<Carrito>> GetAllAsync()
        {
            return await _carritoRepository.GetAllAsync();
        }

        public async Task<Carrito?> GetByIdAsync(int id)
        {
            return await _carritoRepository.GetByIdAsync(id);
        }

        public async Task<bool> CreateAsync(Carrito entity)
        {
            try
            {
                entity.FechaAgregado = DateTime.Now;
                entity.FechaExpiracion = DateTime.Now.AddDays(7);
                await _carritoRepository.AddAsync(entity);
                await _carritoRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateAsync(Carrito entity)
        {
            try
            {
                await _carritoRepository.UpdateAsync(entity);
                await _carritoRepository.SaveChangesAsync();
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
                var carrito = await _carritoRepository.GetByIdAsync(id);
                if (carrito == null) return false;

                await _carritoRepository.DeleteAsync(carrito);
                await _carritoRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<IEnumerable<Carrito>> GetCarritoByUsuarioAsync(int idUsuario)
        {
            return await _carritoRepository.FindAsync(c => c.IdUsuario == idUsuario);
        }

        public async Task<bool> AgregarAlCarritoAsync(int idUsuario, int idLibro, int cantidad)
        {
            try
            {
                // Verificar si el libro ya está en el carrito
                var itemsCarrito = await _carritoRepository.FindAsync(
                    c => c.IdUsuario == idUsuario && c.IdLibro == idLibro);
                var itemExistente = itemsCarrito.FirstOrDefault();

                if (itemExistente != null)
                {
                    // Actualizar cantidad
                    itemExistente.Cantidad += cantidad;
                    await _carritoRepository.UpdateAsync(itemExistente);
                }
                else
                {
                    // Crear nuevo item
                    var nuevoItem = new Carrito
                    {
                        IdUsuario = idUsuario,
                        IdLibro = idLibro,
                        Cantidad = cantidad,
                        FechaAgregado = DateTime.Now,
                        FechaExpiracion = DateTime.Now.AddDays(7)
                    };
                    await _carritoRepository.AddAsync(nuevoItem);
                }

                await _carritoRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ActualizarCantidadAsync(int idCarrito, int nuevaCantidad)
        {
            try
            {
                var item = await _carritoRepository.GetByIdAsync(idCarrito);
                if (item == null) return false;

                if (nuevaCantidad <= 0)
                {
                    await _carritoRepository.DeleteAsync(item);
                }
                else
                {
                    item.Cantidad = nuevaCantidad;
                    await _carritoRepository.UpdateAsync(item);
                }

                await _carritoRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> VaciarCarritoAsync(int idUsuario)
        {
            try
            {
                var items = await _carritoRepository.FindAsync(c => c.IdUsuario == idUsuario);
                foreach (var item in items)
                {
                    await _carritoRepository.DeleteAsync(item);
                }
                await _carritoRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<decimal> CalcularTotalCarritoAsync(int idUsuario)
        {
            var items = await _carritoRepository.FindAsync(c => c.IdUsuario == idUsuario);
            decimal total = 0;

            foreach (var item in items)
            {
                var libro = await _libroRepository.GetByIdAsync(item.IdLibro);
                if (libro != null)
                {
                    total += (libro.Precio) * item.Cantidad;
                }
            }

            return total;
        }

        public async Task<bool> LimpiarCarritosExpiradosAsync()
        {
            try
            {
                var itemsExpirados = await _carritoRepository.FindAsync(
                    c => c.FechaExpiracion < DateTime.Now);

                foreach (var item in itemsExpirados)
                {
                    await _carritoRepository.DeleteAsync(item);
                }

                await _carritoRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}