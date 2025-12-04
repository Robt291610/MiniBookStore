using System.ComponentModel.DataAnnotations;
using MiniBookStore.Models;

namespace MiniBookStore.Views.ViewModels
{
    public class CheckoutViewModel
    {
        // Información de envío
        [Required(ErrorMessage = "El nombre del destinatario es requerido")]
        [StringLength(100)]
        public string NombreDestinatario { get; set; } = string.Empty;

        [Required(ErrorMessage = "La provincia es requerida")]
        [StringLength(100)]
        public string Provincia { get; set; } = string.Empty;

        [Required(ErrorMessage = "El código postal es requerido")]
        public int CodigoPostal { get; set; }

        [Required(ErrorMessage = "El país es requerido")]
        [StringLength(100)]
        public string Pais { get; set; } = "República Dominicana";

        [Required(ErrorMessage = "El teléfono es requerido")]
        [StringLength(20)]
        [Phone(ErrorMessage = "Teléfono inválido")]
        public string Telefono { get; set; } = string.Empty;

        [Required(ErrorMessage = "La dirección es requerida")]
        [StringLength(255)]
        public string Direccion { get; set; } = string.Empty;

        [StringLength(255)]
        public string? Descripcion { get; set; }

        // Información de pago
        [Required(ErrorMessage = "El método de pago es requerido")]
        public string MetodoPago { get; set; } = string.Empty;

        // Código de descuento (opcional)
        [StringLength(50)]
        public string? CodigoDescuento { get; set; }

        // Total del pedido
        public decimal Total { get; set; }

        // Items del carrito
        public List<CheckoutItem> Items { get; set; } = new();
    }
}