
using API1.DTOs.Order;

namespace API1.Services.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderDto>> GetAllOrdersAsync();
        Task<IEnumerable<OrderDto>> GetClientOrdersAsync(int clientId);
        Task<OrderDto> GetOrderByIdAsync(int orderId, int? clientId = null);
        Task<OrderDto> CreateOrderAsync(CreateOrderDto dto, int clientId);
        Task<OrderDto> UpdateOrderAsync(int orderId, UpdateOrderDto dto, int? clientId = null);
        Task DeleteOrderAsync(int orderId, int? clientId = null);
    }
}
