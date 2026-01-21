using AgroTechShop.Data;
using AgroTechShop.Models;
using AgroTechShop.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgroTechShop.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly ApplicationDbContext _context;

        public CartController(ICartService cartService, ApplicationDbContext context)
        {
            _cartService = cartService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var cartItems = await _cartService.GetCartItems();
            var cartTotal = await _cartService.GetCartTotal();

            ViewBag.CartTotal = cartTotal;
            return View(cartItems);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int machineId, int quantity = 1)
        {
            try
            {
                await _cartService.AddToCart(machineId, quantity);
                TempData["SuccessMessage"] = "Товар добавлен в корзину";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction("Machine", "Home", new { id = machineId });
        }

        [HttpPost]
        public async Task<IActionResult> RemoveFromCart(int cartItemId)
        {
            await _cartService.RemoveFromCart(cartItemId);
            TempData["SuccessMessage"] = "Товар удален из корзины";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int cartItemId, int quantity)
        {
            await _cartService.UpdateQuantity(cartItemId, quantity);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> GetCartCount()
        {
            var count = await _cartService.GetCartCount();
            return Content(count.ToString());
        }

        public async Task<IActionResult> Checkout()
        {
            var cartItems = await _cartService.GetCartItems();
            if (!cartItems.Any())
            {
                TempData["ErrorMessage"] = "Корзина пуста";
                return RedirectToAction(nameof(Index));
            }

            var order = new Order();
            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(Order order)
        {
            if (!ModelState.IsValid)
            {
                return View(order);
            }

            try
            {
                var success = await _cartService.Checkout(order);

                if (success)
                {
                    TempData["SuccessMessage"] = $"Заказ #{order.OrderNumber} успешно оформлен! Мы свяжемся с вами для подтверждения.";
                    return RedirectToAction("OrderSuccess", new { orderId = order.Id });
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(order);
            }

            return View(order);
        }

        public IActionResult OrderSuccess(int orderId)
        {
            var order = _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Machine)
                .FirstOrDefault(o => o.Id == orderId);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpPost]
        public async Task<IActionResult> ClearCart()
        {
            await _cartService.ClearCart();
            TempData["SuccessMessage"] = "Корзина очищена";

            return RedirectToAction(nameof(Index));
        }
    }
}