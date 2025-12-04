using Microsoft.AspNetCore.Mvc;
using MiniBookStore.Models;
using MiniBookStore.Services;
using MiniBookStore.Services.Interfaces;

namespace MiniBookStore.Controllers
{
    public class PedidosController : Controller
    {
        private readonly IPedidoService _pedidoService;
        private readonly IDetallePedidoService _detallePedidoService;
        private readonly ILibroService _libroService;
        private readonly IDireccionEnvioService _direccionEnvioService;
        private readonly IPagoService _pagoService;
        private readonly ICarritoService _carritoService;


        public PedidosController(
            IPedidoService pedidoService,
            IDetallePedidoService detallePedidoService,
            ILibroService libroService,
            IDireccionEnvioService direccionEnvioService,
            IPagoService pagoService,
            ICarritoService carritoService)
        {
            _pedidoService = pedidoService;
            _detallePedidoService = detallePedidoService;
            _libroService = libroService;
            _direccionEnvioService = direccionEnvioService;
            _pagoService = pagoService;
            _carritoService = carritoService;
        }

        // GET: Pedidos
        public async Task<IActionResult> Index()
        {
            await SetCartCount();
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr))
            {
                return RedirectToAction("Login", "Account");
            }

            var userId = int.Parse(userIdStr);
            var pedidos = await _pedidoService.GetPedidosByUsuarioAsync(userId);

            // Cargar detalles y libros para cada pedido
            var detallesPorPedido = new Dictionary<int, List<DetallePedido>>();
            var librosPorDetalle = new Dictionary<int, Libro>();

            foreach (var pedido in pedidos)
            {
                var detalles = (await _pedidoService.GetDetallesPedidoAsync(pedido.IdPedido)).ToList();
                detallesPorPedido[pedido.IdPedido] = detalles;

                foreach (var detalle in detalles)
                {
                    var libro = await _libroService.GetByIdAsync(detalle.IdLibro);
                    if (libro != null)
                    {
                        librosPorDetalle[detalle.IdDetalle] = libro;
                    }
                }
            }

            ViewBag.DetallesPorPedido = detallesPorPedido;
            ViewBag.LibrosPorDetalle = librosPorDetalle;

            return View(pedidos);
        }

        // GET: Pedidos/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var pedido = await _pedidoService.GetByIdAsync(id);
            if (pedido == null)
            {
                return NotFound();
            }

            // Verificar que el pedido pertenece al usuario logueado
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || pedido.IdUsuario != int.Parse(userIdStr))
            {
                return Forbid();
            }

            var detalles = await _pedidoService.GetDetallesPedidoAsync(id);

            // Cargar información de libros
            var libros = new Dictionary<int, Libro>();
            foreach (var detalle in detalles)
            {
                var libro = await _libroService.GetByIdAsync(detalle.IdLibro);
                if (libro != null)
                {
                    libros[detalle.IdLibro] = libro;
                }
            }

            // Cargar dirección de envío
            var direcciones = await _direccionEnvioService.GetDireccionesByPedidoAsync(id);
            var direccion = direcciones.FirstOrDefault();

            // Cargar información de pago
            var pagos = await _pagoService.GetPagosByPedidoAsync(id);
            var pago = pagos.FirstOrDefault();

            // Cargar contador del carrito
            await SetCartCount();

            ViewBag.Detalles = detalles;
            ViewBag.Libros = libros;
            ViewBag.Direccion = direccion;
            ViewBag.Pago = pago;

            return View(pedido);
        }

        // POST: Pedidos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Pedido pedido)
        {
            if (ModelState.IsValid)
            {
                var resultado = await _pedidoService.CreateAsync(pedido);
                if (resultado)
                {
                    TempData["Success"] = "Pedido creado exitosamente";
                    return RedirectToAction(nameof(Index));
                }

                TempData["Error"] = "No se pudo crear el pedido";
            }

            return RedirectToAction("Index", "Carrito");
        }

        // POST: Pedidos/CambiarEstado
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id, string estado)
        {
            var resultado = await _pedidoService.CambiarEstadoAsync(id, estado);
            if (resultado)
            {
                TempData["Success"] = "Estado actualizado exitosamente";
                return RedirectToAction(nameof(Details), new { id });
            }

            TempData["Error"] = "No se pudo actualizar el estado";
            return RedirectToAction(nameof(Index));
        }

        private async Task SetCartCount()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (!string.IsNullOrEmpty(userIdStr))
            {
                var userId = int.Parse(userIdStr);
                var items = await _carritoService.GetCarritoByUsuarioAsync(userId);
                ViewBag.CartCount = items.Sum(i => i.Cantidad);
            }
        }

    }
}