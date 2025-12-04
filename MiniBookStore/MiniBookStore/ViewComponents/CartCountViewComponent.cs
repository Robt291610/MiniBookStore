using Microsoft.AspNetCore.Mvc;
using MiniBookStore.Services.Interfaces;

namespace MiniBookStore.ViewComponents
{
    public class CartCountViewComponent : ViewComponent
    {
        private readonly ICarritoService _carritoService;

        public CartCountViewComponent(ICarritoService carritoService)
        {
            _carritoService = carritoService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userIdStr))
            {
                return Content("0");
            }

            var userId = int.Parse(userIdStr);
            var items = await _carritoService.GetCarritoByUsuarioAsync(userId);
            var count = items.Sum(i => i.Cantidad);

            return Content(count.ToString());
        }
    }
}