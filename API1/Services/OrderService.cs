
using API1.DTOs.Order;
using API1.Exceptions;
using API1.Models;
using API1.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace API1.Services
{
    public class OrderService : IOrderService
    {
        private readonly BookShopContext _context;

        public OrderService(BookShopContext context)
        {
            _context = context;
        }

        private IQueryable<OrderDto> BuildOrderQuery()
        {
            return _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Status)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Book)
                .Select(o => new OrderDto
                {
                    OrderId = o.OrderId,
                    CustomerName = o.Customer.FirstName + " " + o.Customer.LastName,
                    CustomerId = o.CustomerId,
                    OrderDate = o.OrderDate ?? DateTime.MinValue,
                    StatusName = o.Status.Name,
                    ShippingAddress = o.ShippingAddress,
                    TotalSum = o.OrderItems.Sum(oi => oi.Book.Price * oi.Quantity),
                    Items = o.OrderItems.Select(oi => new OrderItemDto
                    {
                        BookId = oi.BookId,
                        Quantity = oi.Quantity,
                        BookTitle = oi.Book.Title,
                        Price = oi.Book.Price
                    }).ToList()
                });
        }

        public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
        {
            return await BuildOrderQuery().ToListAsync();
        }

        public async Task<IEnumerable<OrderDto>> GetClientOrdersAsync(int clientId)
        {
            return await BuildOrderQuery()
                .Where(o => o.CustomerId == clientId)
                .ToListAsync();
        }

        public async Task<OrderDto> GetOrderByIdAsync(int orderId, int? clientId = null)
        {
            var order = await BuildOrderQuery()
                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null)
                throw new NotFoundException("Заказ не найден.");

            if (clientId.HasValue && order.CustomerId != clientId.Value)
            {
                throw new NotFoundException("Заказ не найден.");
            }

            return order;
        }

        public async Task<OrderDto> CreateOrderAsync(CreateOrderDto dto, int clientId)
        {
            var bookIds = dto.Items.Select(i => i.BookId).Distinct().ToList();

            var books = await _context.Books
                .Where(b => bookIds.Contains(b.BookId))
                .ToDictionaryAsync(b => b.BookId, b => b);

            if (books.Count != bookIds.Count)
                throw new BadRequestException("Одна или несколько книг не найдены.");

            var newOrder = new Order
            {
                CustomerId = clientId,
                ShippingAddress = dto.ShippingAddress,
                StatusId = 1,
                OrderDate = DateTime.UtcNow
            };

            _context.Orders.Add(newOrder);
            await _context.SaveChangesAsync();

            foreach (var item in dto.Items)
            {
                var book = books[item.BookId];

                newOrder.OrderItems.Add(new OrderItem
                {
                    OrderId = newOrder.OrderId,
                    BookId = item.BookId,
                    Quantity = item.Quantity
                });
            }

            await _context.SaveChangesAsync();

            return await GetOrderByIdAsync(newOrder.OrderId, clientId);
        }

        public async Task<OrderDto> UpdateOrderAsync(int orderId, UpdateOrderDto dto, int? clientId = null)
        {
            var order = await _context.Orders.FindAsync(orderId);

            if (order == null)
                throw new NotFoundException("Заказ не найден.");

            if (clientId.HasValue && order.CustomerId != clientId.Value)
                throw new NotFoundException("Заказ не найден.");

            if (clientId.HasValue && dto.StatusId.HasValue)
                throw new BadRequestException("Клиент не может изменять статус заказа.");

            if (!string.IsNullOrEmpty(dto.ShippingAddress))
                order.ShippingAddress = dto.ShippingAddress;

            if (dto.StatusId.HasValue)
            {
                var statusExists = await _context.Statuses
                    .AnyAsync(s => s.Id == dto.StatusId.Value);

                if (!statusExists)
                    throw new BadRequestException("Неверный статус заказа.");

                order.StatusId = dto.StatusId.Value;
            }

            await _context.SaveChangesAsync();

            return await GetOrderByIdAsync(orderId, clientId);
        }

        public async Task DeleteOrderAsync(int orderId, int? clientId = null)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null)
                throw new NotFoundException("Заказ не найден.");

            if (clientId.HasValue && order.CustomerId != clientId.Value)
                throw new NotFoundException("Заказ не найден.");

            if (clientId.HasValue && order.StatusId != 1)
                throw new BadRequestException("Нельзя удалить обработанный заказ.");

            _context.OrderItems.RemoveRange(order.OrderItems);
            _context.Orders.Remove(order);

            await _context.SaveChangesAsync();
        }
    }
}
