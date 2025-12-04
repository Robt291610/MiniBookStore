using MiniBookStore.Models;
using MiniBookStore.Repository;
using MiniBookStore.Services.Interfaces;

namespace MiniBookStore.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IGenericRepository<Usuario> _usuarioRepository;

        public UsuarioService(IGenericRepository<Usuario> usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public async Task<IEnumerable<Usuario>> GetAllAsync()
        {
            return await _usuarioRepository.GetAllAsync();
        }

        public async Task<Usuario?> GetByIdAsync(int id)
        {
            return await _usuarioRepository.GetByIdAsync(id);
        }

        public async Task<bool> CreateAsync(Usuario entity)
        {
            try
            {
                entity.FechaRegistro = DateTime.Now;
                entity.Activo = true;
                await _usuarioRepository.AddAsync(entity);
                await _usuarioRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateAsync(Usuario entity)
        {
            try
            {
                await _usuarioRepository.UpdateAsync(entity);
                await _usuarioRepository.SaveChangesAsync();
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
                var usuario = await _usuarioRepository.GetByIdAsync(id);
                if (usuario == null) return false;

                await _usuarioRepository.DeleteAsync(usuario);
                await _usuarioRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<Usuario?> GetByEmailAsync(string email)
        {
            var usuarios = await _usuarioRepository.FindAsync(u => u.Email == email);
            return usuarios.FirstOrDefault();
        }

        public async Task<bool> ValidarCredencialesAsync(string email, string contrasena)
        {
            try
            {
                var usuario = await GetByEmailAsync(email);
                if (usuario == null || !usuario.Activo)
                {
                    return false;
                }

                // IMPORTANTE: En producción deberías usar hashing (BCrypt, Argon2, etc.)
                // Por ahora hacemos comparación simple
                return usuario.ContrasenaHash == contrasena;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<IEnumerable<Usuario>> GetUsuariosActivosAsync()
        {
            return await _usuarioRepository.FindAsync(u => u.Activo == true);
        }

        public async Task<bool> CambiarEstadoAsync(int idUsuario, bool activo)
        {
            try
            {
                var usuario = await _usuarioRepository.GetByIdAsync(idUsuario);
                if (usuario == null) return false;

                usuario.Activo = activo;
                await _usuarioRepository.UpdateAsync(usuario);
                await _usuarioRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}