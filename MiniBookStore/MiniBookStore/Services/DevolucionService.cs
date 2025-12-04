using MiniBookStore.Models;
using MiniBookStore.Repository;
using MiniBookStore.Services.Interfaces;

namespace MiniBookStore.Services
{
    public class DevolucionService : IDevolucionService
    {
        private readonly IGenericRepository<Devolucion> _devolucionRepository;

        public DevolucionService(IGenericRepository<Devolucion> devolucionRepository)
        {
            _devolucionRepository = devolucionRepository;
        }

        public async Task<IEnumerable<Devolucion>> GetAllAsync()
        {
            return await _devolucionRepository.GetAllAsync();
        }

        public async Task<Devolucion?> GetByIdAsync(int id)
        {
            return await _devolucionRepository.GetByIdAsync(id);
        }

        public async Task<bool> CreateAsync(Devolucion entity)
        {
            try
            {
                entity.FechaSolicitud = DateTime.Now;
                await _devolucionRepository.AddAsync(entity);
                await _devolucionRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateAsync(Devolucion entity)
        {
            try
            {
                await _devolucionRepository.UpdateAsync(entity);
                await _devolucionRepository.SaveChangesAsync();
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
                var devolucion = await _devolucionRepository.GetByIdAsync(id);
                if (devolucion == null) return false;

                await _devolucionRepository.DeleteAsync(devolucion);
                await _devolucionRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<IEnumerable<Devolucion>> GetDevolucionesByPedidoAsync(int idPedido)
        {
            return await _devolucionRepository.FindAsync(d => d.IdPedido == idPedido);
        }

        public async Task<bool> SolicitarDevolucionAsync(int idPedido, string motivo)
        {
            try
            {
                var devolucion = new Devolucion
                {
                    IdPedido = idPedido,
                    Motivo = motivo,
                    FechaSolicitud = DateTime.Now,
                    CodigoDevolucion = await GenerarCodigoDevolucionAsync()
                };

                await _devolucionRepository.AddAsync(devolucion);
                await _devolucionRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> AprobarDevolucionAsync(int idDevolucion)
        {
            try
            {
                var devolucion = await _devolucionRepository.GetByIdAsync(idDevolucion);
                if (devolucion == null) return false;

                // Aquí podrías agregar más lógica de aprobación
                await _devolucionRepository.UpdateAsync(devolucion);
                await _devolucionRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ProcesarReembolsoAsync(int idDevolucion)
        {
            try
            {
                var devolucion = await _devolucionRepository.GetByIdAsync(idDevolucion);
                if (devolucion == null) return false;

                devolucion.FechaReembolso = DateTime.Now;
                await _devolucionRepository.UpdateAsync(devolucion);
                await _devolucionRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<string> GenerarCodigoDevolucionAsync()
        {
            return await Task.FromResult($"DEV-{DateTime.Now:yyyyMMddHHmmss}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}");
        }
    }
}