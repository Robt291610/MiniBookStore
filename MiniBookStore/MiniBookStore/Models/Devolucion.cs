using System;
using System.ComponentModel.DataAnnotations;

namespace MiniBookStore.Models
{
    public class Devolucion
    {
        [Key]
        public int IdDevolucion { get; set; }

        public int IdPedido { get; set; }

        public string Motivo { get; set; }
        public DateTime FechaSolicitud { get; set; }
        public string CodigoDevolucion { get; set; }
        public DateTime? FechaReembolso { get; set; }
    }
}
