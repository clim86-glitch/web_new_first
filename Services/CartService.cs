using AgroTechShop.Data;
using AgroTechShop.Models;
using Microsoft.EntityFrameworkCore;

namespace AgroTechShop.Services
{
    public interface ICartService
    {
        Task AddToCart(int machineId, int quantity = 1);
        Task RemoveFromCart(int cartItemId);
        Task UpdateQuantity(int cartItemId, int quantity);
        Task<List<CartItem>> GetCartItems();
        Task<int> GetCartCount();
        Task<decimal> GetCartTotal();
        Task ClearCart();
        Task<bool> Checkout(Order order);
    }

    public class CartService : ICartService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private string SessionId => GetOrCreateSessionId();

        public CartService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        private string GetOrCreateSessionId()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session == null)
                throw new InvalidOperationException("Сессия не доступна");

            var sessionId = session.GetString("CartSessionId");
            if (string.IsNullOrEmpty(sessionId))
            {
                sessionId = Guid.NewGuid().ToString();
                session.SetString("CartSessionId", sessionId);
            }

            return sessionId;
        }

        public async Task AddToCart(int machineId, int quantity = 1)
        {
            var machine = await _context.Machines.FindAsync(machineId);
            if (machine == null)
                throw new ArgumentException("Техника не найдена");

            if (!machine.InStock)
                throw new InvalidOperationException("Техника отсутствует в наличии");

            var existingCartItem = await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.SessionId == SessionId && ci.MachineId == machineId);

            if (existingCartItem != null)
            {
                existingCartItem.Quantity += quantity;
            }
            else
            {
                var cartItem = new CartItem
                {
                    SessionId = SessionId,
                    MachineId = machineId,
                    Quantity = quantity,
                    AddedDate = DateTime.Now
                };
                _context.CartItems.Add(cartItem);
            }

            await _context.SaveChangesAsync();
        }

        public async Task RemoveFromCart(int cartItemId)
        {
            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.Id == cartItemId && ci.SessionId == SessionId);

            if (cartItem != null)
            {
                _context.CartItems.Remove(cartItem);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateQuantity(int cartItemId, int quantity)
        {
            if (quantity < 1) quantity = 1;
            if (quantity > 100) quantity = 100;

            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.Id == cartItemId && ci.SessionId == SessionId);

            if (cartItem != null)
            {
                cartItem.Quantity = quantity;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<CartItem>> GetCartItems()
        {
            return await _context.CartItems
                .Include(ci => ci.Machine)
                .Where(ci => ci.SessionId == SessionId)
                .OrderByDescending(ci => ci.AddedDate)
                .ToListAsync();
        }

        public async Task<int> GetCartCount()
        {
            return await _context.CartItems
                .Where(ci => ci.SessionId == SessionId)
                .SumAsync(ci => ci.Quantity);
        }

        public async Task<decimal> GetCartTotal()
        {
            var cartItems = await GetCartItems();
            return cartItems.Sum(ci => ci.Machine.Price * ci.Quantity);
        }

        public async Task ClearCart()
        {
            var cartItems = await _context.CartItems
                .Where(ci => ci.SessionId == SessionId)
                .ToListAsync();

            _context.CartItems.RemoveRange(cartItems);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> Checkout(Order order)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Получаем товары из корзины
                var cartItems = await GetCartItems();
                if (!cartItems.Any())
                    throw new InvalidOperationException("Корзина пуста");

                // Проверяем наличие товаров
                foreach (var cartItem in cartItems)
                {
                    if (!cartItem.Machine.InStock)
                        throw new InvalidOperationException($"Товар '{cartItem.Machine.Name}' отсутствует в наличии");
                }

                // Рассчитываем общую сумму
                order.TotalAmount = cartItems.Sum(ci => ci.Machine.Price * ci.Quantity);

                // Создаем заказ
                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                // Создаем элементы заказа
                foreach (var cartItem in cartItems)
                {
                    var orderItem = new OrderItem
                    {
                        OrderId = order.Id,
                        MachineId = cartItem.MachineId,
                        Quantity = cartItem.Quantity,
                        UnitPrice = cartItem.Machine.Price
                    };
                    _context.OrderItems.Add(orderItem);
                }

                // Очищаем корзину
                await ClearCart();

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}