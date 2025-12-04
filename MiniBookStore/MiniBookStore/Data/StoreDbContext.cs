using Microsoft.EntityFrameworkCore;
using MiniBookStore.Models;

namespace MiniBookStore.Data
{
    public class StoreDbContext : DbContext
    {
        public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options)
        {
        }

        public DbSet<Categoria> Categoria { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Libro> Libros { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<DetallePedido> DetallesPedidos { get; set; }
        public DbSet<Carrito> Carritos { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<Devolucion> Devoluciones { get; set; }
        public DbSet<DireccionEnvio> DireccionesEnvio { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<DetallePedido>()
                .HasKey(d => d.IdDetalle);

            modelBuilder.Entity<Categoria>()
                .HasKey(c => c.IdCategoria);

            modelBuilder.Entity<Producto>()
                .HasKey(p => p.IdProducto);

            modelBuilder.Entity<Libro>()
                .HasKey(l => l.IdLibro);

            modelBuilder.Entity<Usuario>()
                .HasKey(u => u.IdUsuario);

            modelBuilder.Entity<Pedido>()
                .HasKey(p => p.IdPedido);

            modelBuilder.Entity<Carrito>()
                .HasKey(c => c.IdCarrito);

            modelBuilder.Entity<Pago>()
                .HasKey(p => p.IdPago);

            modelBuilder.Entity<Devolucion>()
                .HasKey(d => d.IdDevolucion);

            modelBuilder.Entity<DireccionEnvio>()
                .HasKey(d => d.IdDireccion);
        }
    }
}