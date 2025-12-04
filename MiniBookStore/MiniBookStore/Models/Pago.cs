using System;
using System.ComponentModel.DataAnnotations;

namespace MiniBookStore.Models
{
    public class Pago
    {
        [Key]
        public int IdPago { get; set; }

        [Required]
        public int IdPedido { get; set; }

        [Required]
        [MaxLength(50)]
        public string MetodoPago { get; set; }

        public DateTime FechaPago { get; set; } = DateTime.Now;

        [Required]
        public decimal Monto { get; set; }

        [MaxLength(50)]
        public string EstadoPago { get; set; }
    }
}
