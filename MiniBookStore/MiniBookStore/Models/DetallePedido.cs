using System.ComponentModel.DataAnnotations;

namespace MiniBookStore.Models
{
    public class DetallePedido
    {
        [Key]
        public int IdDetalle { get; set; }
        public int IdPedido { get; set; }

        public int IdLibro { get; set; }

        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }

        public string? MetodoPago { get; set; }
        public string? CodigoDescuento { get; set; }
    }
}
