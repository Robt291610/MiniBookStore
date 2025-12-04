using MiniBookStore.Models;
using MiniBookStore.Repository;
using MiniBookStore.Services.Interfaces;

namespace MiniBookStore.Services
{
    public class PagoService : IPagoService
    {
        private readonly IGenericRepository<Pago> _pagoRepository;

        public PagoService(IGenericRepository<Pago> pagoRepository)
        {
            _pagoRepository = pagoRepository;
        }

        public async Task<IEnumerable<Pago>> GetAllAsync()
        {
            return await _pagoRepository.GetAllAsync();
        }

        public async Task<Pago?> GetByIdAsync(int id)
        {
            return await _pagoRepository.GetByIdAsync(id);
        }

        public async Task<bool> CreateAsync(Pago entity)
        {
            try
            {
                entity.FechaPago = DateTime.Now;
                await _pagoRepository.AddAsync(entity);
                await _pagoRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateAsync(Pago entity)
        {
            try
            {
                await _pagoRepository.UpdateAsync(entity);
                await _pagoRepository.SaveChangesAsync();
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
                var pago = await _pagoRepository.GetByIdAsync(id);
                if (pago == null) return false;

                await _pagoRepository.DeleteAsync(pago);
                await _pagoRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<IEnumerable<Pago>> GetPagosByPedidoAsync(int idPedido)
        {
            return await _pagoRepository.FindAsync(p => p.IdPedido == idPedido);
        }

        public async Task<IEnumerable<Pago>> GetPagosByEstadoAsync(string estado)
        {
            return await _pagoRepository.FindAsync(p => p.EstadoPago == estado);
        }

        public async Task<bool> ProcesarPagoAsync(int idPedido, string metodoPago, decimal monto)
        {
            try
            {
                var pago = new Pago
                {
                    IdPedido = idPedido,
                    MetodoPago = metodoPago,
                    Monto = monto,
                    FechaPago = DateTime.Now,
                    EstadoPago = "Procesando"
                };

                await _pagoRepository.AddAsync(pago);
                await _pagoRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ConfirmarPagoAsync(int idPago)
        {
            try
            {
                var pago = await _pagoRepository.GetByIdAsync(idPago);
                if (pago == null) return false;

                pago.EstadoPago = "Confirmado";
                await _pagoRepository.UpdateAsync(pago);
                await _pagoRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> RechazarPagoAsync(int idPago)
        {
            try
            {
                var pago = await _pagoRepository.GetByIdAsync(idPago);
                if (pago == null) return false;

                pago.EstadoPago = "Rechazado";
                await _pagoRepository.UpdateAsync(pago);
                await _pagoRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}