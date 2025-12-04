using MiniBookStore.Models;
using MiniBookStore.Repository;
using MiniBookStore.Services.Interfaces;

namespace MiniBookStore.Services
{
    public class DireccionEnvioService : IDireccionEnvioService
    {
        private readonly IGenericRepository<DireccionEnvio> _direccionRepository;

        public DireccionEnvioService(IGenericRepository<DireccionEnvio> direccionRepository)
        {
            _direccionRepository = direccionRepository;
        }

        public async Task<IEnumerable<DireccionEnvio>> GetAllAsync()
        {
            return await _direccionRepository.GetAllAsync();
        }

        public async Task<DireccionEnvio?> GetByIdAsync(int id)
        {
            return await _direccionRepository.GetByIdAsync(id);
        }

        public async Task<bool> CreateAsync(DireccionEnvio entity)
        {
            try
            {
                if (!await ValidarDireccionAsync(entity))
                    return false;

                await _direccionRepository.AddAsync(entity);
                await _direccionRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateAsync(DireccionEnvio entity)
        {
            try
            {
                if (!await ValidarDireccionAsync(entity))
                    return false;

                await _direccionRepository.UpdateAsync(entity);
                await _direccionRepository.SaveChangesAsync();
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
                var direccion = await _direccionRepository.GetByIdAsync(id);
                if (direccion == null) return false;

                await _direccionRepository.DeleteAsync(direccion);
                await _direccionRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<IEnumerable<DireccionEnvio>> GetDireccionesByPedidoAsync(int idPedido)
        {
            return await _direccionRepository.FindAsync(d => d.IdPedido == idPedido);
        }

        public async Task<DireccionEnvio?> GetDireccionActivaByPedidoAsync(int idPedido)
        {
            var direcciones = await _direccionRepository.FindAsync(d => d.IdPedido == idPedido);
            return direcciones.FirstOrDefault();
        }

        public async Task<bool> ValidarDireccionAsync(DireccionEnvio direccion)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(direccion.NombreDestinatario))
                return false;

            if (string.IsNullOrWhiteSpace(direccion.Provincia))
                return false;

            if (string.IsNullOrWhiteSpace(direccion.Pais))
                return false;

            if (string.IsNullOrWhiteSpace(direccion.Telefono))
                return false;

            return await Task.FromResult(true);
        }
    }
}