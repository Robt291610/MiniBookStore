using System.ComponentModel.DataAnnotations;

namespace MiniBookStore.Models
{
    public class DireccionEnvio
    {
        [Key]
        public int IdDireccion { get; set; }

        public int IdPedido { get; set; }

        public string NombreDestinatario { get; set; }
        public string Provincia { get; set; }
        public short CodigoPostal { get; set; }
        public string Pais { get; set; }
        public string? Telefono { get; set; }

        public string? Nombre { get; set; }
        public string? Descripcion { get; set; }
    }
}
