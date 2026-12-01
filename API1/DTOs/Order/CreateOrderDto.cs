
using System.ComponentModel.DataAnnotations;

namespace API1.DTOs.Order
{
    public class CreateOrderDto
    {
        public string? ShippingAddress { get; set; }

        [Required]
        [MinLength(1)]
        public List<CreateOrderItemDto> Items { get; set; } = new();
    }
}
