using MiniBookStore.Models;

namespace MiniBookStore.Services.Interfaces
{
    public interface IUsuarioService : IGenericService<Usuario>
    {
        Task<Usuario?> GetByEmailAsync(string email);
        Task<bool> ValidarCredencialesAsync(string email, string contrasena);
        Task<IEnumerable<Usuario>> GetUsuariosActivosAsync();
        Task<bool> CambiarEstadoAsync(int idUsuario, bool activo);
    }
}