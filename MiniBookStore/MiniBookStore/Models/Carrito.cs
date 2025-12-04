using System;
using System.ComponentModel.DataAnnotations;

namespace MiniBookStore.Models
{
    public class Carrito
    {
        [Key]
        public int IdCarrito { get; set; }

        public int IdUsuario { get; set; }

        public int IdLibro { get; set; }

        public int Cantidad { get; set; }

        public DateTime FechaAgregado { get; set; }
        public DateTime? FechaExpiracion { get; set; }
    }
}
