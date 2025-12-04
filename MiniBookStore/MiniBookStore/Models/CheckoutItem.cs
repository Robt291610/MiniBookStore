namespace MiniBookStore.Models
{
    public class CheckoutItem
    {
        public int IdLibro { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string? ImagenUrl { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal => Cantidad * PrecioUnitario;
    }
}
