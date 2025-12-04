using Microsoft.AspNetCore.Mvc;
using MiniBookStore.Models;
using MiniBookStore.Services;
using MiniBookStore.Services.Interfaces;
using MiniBookStore.ViewModels;
using MiniBookStore.Views.ViewModels;

namespace MiniBookStore.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IPedidoService _pedidoService;
        private readonly ICarritoService _carritoService;

        public AccountController(
            IUsuarioService usuarioService,
            IPedidoService pedidoService,
            ICarritoService carritoService)
        {
            _usuarioService = usuarioService;
            _pedidoService = pedidoService;
            _carritoService = carritoService;
        }

        // GET: Account/Login
        [HttpGet]
        public IActionResult Login()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("UserId")))
            {
                return RedirectToAction("Index", "Home");
            }

            return View(new LoginViewModel());
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var esValido = await _usuarioService.ValidarCredencialesAsync(model.Email, model.Password);

                if (esValido)
                {
                    var usuario = await _usuarioService.GetByEmailAsync(model.Email);

                    if (usuario != null)
                    {
                        // Guardar información en sesión
                        HttpContext.Session.SetString("UserId", usuario.IdUsuario.ToString());
                        HttpContext.Session.SetString("UserEmail", usuario.Email ?? "");
                        HttpContext.Session.SetString("UserName", usuario.Nombre ?? "Usuario");

                        return RedirectToAction("Index", "Home");
                    }
                }

                ModelState.AddModelError("", "Email o contraseña incorrectos");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al intentar iniciar sesión. Por favor intente nuevamente.");
 
                Console.WriteLine($"Error en Login: {ex.Message}");
            }

            return View(model);
        }

        /*// GET: Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }*/

        
        /*[HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Verificar si el email ya existe
                    var usuarioExistente = await _usuarioService.GetByEmailAsync(usuario.Email);
                    if (usuarioExistente != null)
                    {
                        ModelState.AddModelError("Email", "Este email ya está registrado");
                        return View(usuario);
                    }

                    var resultado = await _usuarioService.CreateAsync(usuario);
                    if (resultado)
                    {
                        TempData["Success"] = "Usuario registrado exitosamente. Por favor inicie sesión.";
                        return RedirectToAction(nameof(Login));
                    }

                    ModelState.AddModelError("", "No se pudo crear el usuario");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al crear el usuario");
                    Console.WriteLine($"Error en Register: {ex.Message}");
                }
            }

            return View(usuario);
        }*/

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr))
            {
                return RedirectToAction(nameof(Login));
            }

            var userId = int.Parse(userIdStr);
            var usuario = await _usuarioService.GetByIdAsync(userId);

            if (usuario == null)
            {
                return RedirectToAction(nameof(Login));
            }

            // Obtener estadísticas
            var pedidos = await _pedidoService.GetPedidosByUsuarioAsync(userId);
            ViewBag.TotalOrders = pedidos.Count();

            var items = await _carritoService.GetCarritoByUsuarioAsync(userId);
            ViewBag.CartCount = items.Sum(i => i.Cantidad);

            return View(usuario);
        }

        // POST: Account/Profile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(Usuario usuario)
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr) || int.Parse(userIdStr) != usuario.IdUsuario)
            {
                return RedirectToAction(nameof(Login));
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var resultado = await _usuarioService.UpdateAsync(usuario);
                    if (resultado)
                    {
                        // Actualizar nombre en sesión
                        HttpContext.Session.SetString("UserName", usuario.Nombre ?? "Usuario");

                        TempData["Success"] = "Profile updated successfully";
                        return RedirectToAction(nameof(Profile));
                    }

                    TempData["Error"] = "Could not update profile";
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "An error occurred while updating profile";
                    Console.WriteLine($"Error in Profile Update: {ex.Message}");
                }
            }

            // Si hay errores, recargar estadísticas
            var pedidos = await _pedidoService.GetPedidosByUsuarioAsync(usuario.IdUsuario);
            ViewBag.TotalOrders = pedidos.Count();

            var items = await _carritoService.GetCarritoByUsuarioAsync(usuario.IdUsuario);
            ViewBag.CartCount = items.Sum(i => i.Cantidad);

            return View(usuario);
        }

        // GET: Account/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }


    }
}