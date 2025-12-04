using Microsoft.AspNetCore.Mvc;
using MiniBookStore.Services.Interfaces;

namespace MiniBookStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILibroService _libroService;
        private readonly ICategoriaService _categoriaService;
        private readonly ICarritoService _carritoService;

        public HomeController(
            ILibroService libroService,
            ICategoriaService categoriaService,
            ICarritoService carritoService)
        {
            _libroService = libroService;
            _categoriaService = categoriaService;
            _carritoService = carritoService;
        }

        public async Task<IActionResult> Index()
        {
            await SetCartCount();
            var libros = await _libroService.GetLibrosDisponiblesAsync();
            return View(libros);
        }

        public async Task<IActionResult> Search(string query)
        {
            await SetCartCount();

            if (string.IsNullOrWhiteSpace(query))
            {
                return RedirectToAction(nameof(Index));
            }

            var todosLibros = await _libroService.GetAllAsync();
            var resultados = todosLibros.Where(l =>
                l.Titulo.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (l.Descripcion != null && l.Descripcion.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                (l.Editorial != null && l.Editorial.Contains(query, StringComparison.OrdinalIgnoreCase))
            );

            return View("Index", resultados);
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

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}