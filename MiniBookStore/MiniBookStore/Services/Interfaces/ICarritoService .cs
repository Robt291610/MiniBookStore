using MiniBookStore.Models;

namespace MiniBookStore.Services.Interfaces
{
    public interface ICarritoService : IGenericService<Carrito>
    {
        Task<IEnumerable<Carrito>> GetCarritoByUsuarioAsync(int idUsuario);
        Task<bool> AgregarAlCarritoAsync(int idUsuario, int idLibro, int cantidad);
        Task<bool> ActualizarCantidadAsync(int idCarrito, int nuevaCantidad);
        Task<bool> VaciarCarritoAsync(int idUsuario);
        Task<decimal> CalcularTotalCarritoAsync(int idUsuario);
        Task<bool> LimpiarCarritosExpiradosAsync();
    }
}