using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MiniBookStore.Models
{
    public class Pedido
    {
        [Key]
        public int IdPedido { get; set; }

        public int IdUsuario { get; set; }

        public DateTime FechaPedido { get; set; } = DateTime.Now;

        public string Estado { get; set; }
        public decimal Total { get; set; }
    }
}
