using Microsoft.AspNetCore.Mvc;
using MiniBookStore.Models;
using MiniBookStore.Services;
using MiniBookStore.Services.Interfaces;

namespace MiniBookStore.Controllers
{
    public class LibrosController : Controller
    {
        private readonly ILibroService _libroService;
        private readonly ICategoriaService _categoriaService;
        private readonly ICarritoService _carritoService;

        public LibrosController(
                ILibroService libroService,
                ICategoriaService categoriaService,
                ICarritoService carritoService)
        {
                _libroService = libroService;
                _categoriaService = categoriaService;
                _carritoService = carritoService;
        }

        // GET: Libros
        public async Task<IActionResult> Index()
        {
            var libros = await _libroService.GetAllAsync();
            return View(libros);
        }

        // GET: Libros/Details/5
        public async Task<IActionResult> Details(int id)
        {
            await SetCartCount();

            var libro = await _libroService.GetByIdAsync(id);
            if (libro == null)
            {
                return NotFound();
            }

            return View(libro);
        }

        // GET: Libros/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Categorias = await _categoriaService.GetAllAsync();
            return View();
        }

        // POST: Libros/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Libro libro)
        {
            if (ModelState.IsValid)
            {
                var resultado = await _libroService.CreateAsync(libro);
                if (resultado)
                {
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "No se pudo crear el libro");
            }

            ViewBag.Categorias = await _categoriaService.GetAllAsync();
            return View(libro);
        }

        // GET: Libros/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var libro = await _libroService.GetByIdAsync(id);
            if (libro == null)
            {
                return NotFound();
            }

            ViewBag.Categorias = await _categoriaService.GetAllAsync();
            return View(libro);
        }

        // POST: Libros/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Libro libro)
        {
            if (id != libro.IdLibro)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var resultado = await _libroService.UpdateAsync(libro);
                if (resultado)
                {
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "No se pudo actualizar el libro");
            }

            ViewBag.Categorias = await _categoriaService.GetAllAsync();
            return View(libro);
        }

        // GET: Libros/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var libro = await _libroService.GetByIdAsync(id);
            if (libro == null)
            {
                return NotFound();
            }

            return View(libro);
        }

        // POST: Libros/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var resultado = await _libroService.DeleteAsync(id);
            if (resultado)
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Delete), new { id });
        }

        // GET: Libros/ByCategoria/5
        public async Task<IActionResult> ByCategoria(int id)
        {
            var libros = await _categoriaService.GetLibrosByCategoriaAsync(id);
            ViewBag.Categoria = await _categoriaService.GetByIdAsync(id);
            return View("Index", libros);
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