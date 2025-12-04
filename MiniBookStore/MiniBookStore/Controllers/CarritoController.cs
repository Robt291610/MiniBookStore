using Microsoft.AspNetCore.Mvc;
using MiniBookStore.Services.Interfaces;
using MiniBookStore.Views.ViewModels;
using MiniBookStore.Models;

namespace MiniBookStore.Controllers
{
    public class CarritoController : Controller
    {
        private readonly ICarritoService _carritoService;
        private readonly ILibroService _libroService;
        private readonly IPedidoService _pedidoService;
        private readonly IDetallePedidoService _detallePedidoService;
        private readonly IDireccionEnvioService _direccionEnvioService;
        private readonly IPagoService _pagoService;

        public CarritoController(
            ICarritoService carritoService,
            ILibroService libroService,
            IPedidoService pedidoService,
            IDetallePedidoService detallePedidoService,
            IDireccionEnvioService direccionEnvioService,
            IPagoService pagoService)
        {
            _carritoService = carritoService;
            _libroService = libroService;
            _pedidoService = pedidoService;
            _detallePedidoService = detallePedidoService;
            _direccionEnvioService = direccionEnvioService;
            _pagoService = pagoService;
        }

        // GET: Carrito
        public async Task<IActionResult> Index()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr))
            {
                return RedirectToAction("Login", "Account");
            }

            var userId = int.Parse(userIdStr);
            var items = await _carritoService.GetCarritoByUsuarioAsync(userId);

            var itemsConLibros = new List<dynamic>();
            foreach (var item in items)
            {
                var libro = await _libroService.GetByIdAsync(item.IdLibro);
                itemsConLibros.Add(new { Carrito = item, Libro = libro });
            }

            ViewBag.Total = await _carritoService.CalcularTotalCarritoAsync(userId);
            ViewBag.CartCount = items.Sum(i => i.Cantidad);

            return View(itemsConLibros);
        }

        // GET: Carrito/Checkout
        public async Task<IActionResult> Checkout()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr))
            {
                return RedirectToAction("Login", "Account");
            }

            var userId = int.Parse(userIdStr);
            var items = await _carritoService.GetCarritoByUsuarioAsync(userId);

            if (!items.Any())
            {
                TempData["Error"] = "Tu carrito está vacío";
                return RedirectToAction(nameof(Index));
            }

            var model = new CheckoutViewModel();

            foreach (var item in items)
            {
                var libro = await _libroService.GetByIdAsync(item.IdLibro);
                if (libro != null)
                {
                    model.Items.Add(new CheckoutItem
                    {
                        IdLibro = libro.IdLibro,
                        Titulo = libro.Titulo,
                        ImagenUrl = libro.ImagenUrl,
                        Cantidad = item.Cantidad,
                        PrecioUnitario = libro.Precio
                    });
                }
            }

            model.Total = await _carritoService.CalcularTotalCarritoAsync(userId);
            ViewBag.CartCount = items.Sum(i => i.Cantidad);

            return View(model);
        }

        // POST: Carrito/ProcessCheckout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessCheckout(CheckoutViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var userIdStr = HttpContext.Session.GetString("UserId");
                var userId = int.Parse(userIdStr!);
                var items = await _carritoService.GetCarritoByUsuarioAsync(userId);

                foreach (var item in items)
                {
                    var libro = await _libroService.GetByIdAsync(item.IdLibro);
                    if (libro != null)
                    {
                        model.Items.Add(new CheckoutItem
                        {
                            IdLibro = libro.IdLibro,
                            Titulo = libro.Titulo,
                            ImagenUrl = libro.ImagenUrl,
                            Cantidad = item.Cantidad,
                            PrecioUnitario = libro.Precio
                        });
                    }
                }

                model.Total = await _carritoService.CalcularTotalCarritoAsync(userId);
                return View("Checkout", model);
            }

            try
            {
                var userIdStr = HttpContext.Session.GetString("UserId");
                if (string.IsNullOrEmpty(userIdStr))
                {
                    return RedirectToAction("Login", "Account");
                }

                var userId = int.Parse(userIdStr);
                var items = await _carritoService.GetCarritoByUsuarioAsync(userId);

                if (!items.Any())
                {
                    TempData["Error"] = "Tu carrito está vacío";
                    return RedirectToAction(nameof(Index));
                }

                // Crear el pedido
                var pedido = new MiniBookStore.Models.Pedido
                {
                    IdUsuario = userId,
                    FechaPedido = DateTime.Now,
                    Estado = "Pendiente",
                    Total = model.Total
                };

                var pedidoCreado = await _pedidoService.CreateAsync(pedido);
                if (!pedidoCreado)
                {
                    TempData["Error"] = "No se pudo crear el pedido";
                    return RedirectToAction("Checkout");
                }

                // Obtener el ID del pedido recién creado
                var pedidos = await _pedidoService.GetPedidosByUsuarioAsync(userId);
                var ultimoPedido = pedidos.OrderByDescending(p => p.FechaPedido).First();

                // Crear detalles del pedido
                foreach (var item in items)
                {
                    var libro = await _libroService.GetByIdAsync(item.IdLibro);
                    if (libro != null)
                    {
                        var detalle = new MiniBookStore.Models.DetallePedido
                        {
                            IdPedido = ultimoPedido.IdPedido,
                            IdLibro = libro.IdLibro,
                            Cantidad = item.Cantidad,
                            PrecioUnitario = libro.Precio,
                            MetodoPago = model.MetodoPago,
                            CodigoDescuento = model.CodigoDescuento
                        };

                        await _detallePedidoService.CreateAsync(detalle);

                        // Actualizar stock
                        await _libroService.ActualizarStockAsync(libro.IdLibro, -item.Cantidad);
                    }
                }

                // Crear dirección de envío
                var direccion = new MiniBookStore.Models.DireccionEnvio
                {
                    IdPedido = ultimoPedido.IdPedido,
                    NombreDestinatario = model.NombreDestinatario,
                    Provincia = model.Provincia,
                    CodigoPostal = Convert.ToInt16(model.CodigoPostal),
                    Pais = model.Pais,
                    Telefono = model.Telefono,
                    Nombre = model.Direccion,
                    Descripcion = model.Descripcion
                };

                await _direccionEnvioService.CreateAsync(direccion);

                // Crear registro de pago
                var pago = new MiniBookStore.Models.Pago
                {
                    IdPedido = ultimoPedido.IdPedido,
                    MetodoPago = model.MetodoPago,
                    FechaPago = DateTime.Now,
                    Monto = model.Total,
                    EstadoPago = "Procesando"
                };

                await _pagoService.CreateAsync(pago);

                // Vaciar el carrito
                await _carritoService.VaciarCarritoAsync(userId);

                TempData["Success"] = $"¡Pedido #{ultimoPedido.IdPedido} creado exitosamente!";
                return RedirectToAction("Details", "Pedidos", new { id = ultimoPedido.IdPedido });
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Ocurrió un error al procesar tu pedido. Por favor intenta nuevamente.";
                Console.WriteLine($"Error en ProcessCheckout: {ex.Message}");
                return RedirectToAction("Checkout");
            }
        }

        // POST: Carrito/Agregar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Agregar(int idLibro, int cantidad = 1)
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr))
            {
                return RedirectToAction("Login", "Account");
            }

            var userId = int.Parse(userIdStr);
            var resultado = await _carritoService.AgregarAlCarritoAsync(userId, idLibro, cantidad);

            if (resultado)
            {
                TempData["Success"] = "Libro agregado al carrito";
            }
            else
            {
                TempData["Error"] = "No se pudo agregar el libro al carrito";
            }

            return RedirectToAction("Details", "Libros", new { id = idLibro });
        }

        // POST: Carrito/ActualizarCantidad
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActualizarCantidad(int idCarrito, int cantidad)
        {
            var resultado = await _carritoService.ActualizarCantidadAsync(idCarrito, cantidad);

            if (resultado)
            {
                return Json(new { success = true });
            }

            return Json(new { success = false });
        }

        // POST: Carrito/Eliminar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var resultado = await _carritoService.DeleteAsync(id);

            if (resultado)
            {
                TempData["Success"] = "Item eliminado del carrito";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Carrito/Vaciar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Vaciar()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr))
            {
                return RedirectToAction("Login", "Account");
            }

            var userId = int.Parse(userIdStr);
            var resultado = await _carritoService.VaciarCarritoAsync(userId);

            if (resultado)
            {
                TempData["Success"] = "Carrito vaciado";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}