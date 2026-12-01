
namespace API1.DTOs.Order
{
    public class OrderDto
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public string StatusName { get; set; } = string.Empty;
        public string? ShippingAddress { get; set; }
        public decimal TotalSum { get; set; }
        public List<OrderItemDto> Items { get; set; } = new();
    }
}
