using FinalDataLayerLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace FinalDataLayerLibrary.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly AppDbContext _context;

        public OrderService(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(FinalOrder order)  // Метод добавления книги
        {
            await _context.Order.AddAsync(order);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id) // Метод удаления книги
        {
            var order = await _context.Order.FindAsync(id);
            if (order is not null)
            {
                _context.Order.Remove(order);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<FinalOrder>> GetAllOrderAsync() // Метод получения книг
        {
            return await _context.Order.ToListAsync();
        }

        public async Task<FinalOrder> GetOrderByIdAsync(int id) // Метод получения книги по номеру
        {
            return await _context.Order.FindAsync(id);
        }

        public async Task UpdateAsync(int id, FinalOrder updatedOrder) // Метод обновления книги
        {
            var order = await _context.Order.FindAsync(id);
            if (order is not null)
            {
                order.OrderDate = updatedOrder.OrderDate;
                order.DeliveryDate = updatedOrder.DeliveryDate;
                order.OrderStatus = updatedOrder.OrderStatus;
                order.ClientName = updatedOrder.ClientName;
                order.PickupCode = updatedOrder.PickupCode;
                await _context.SaveChangesAsync();
            }
        }
    }
}
