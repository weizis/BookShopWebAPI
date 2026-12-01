
using System.ComponentModel.DataAnnotations;

namespace API1.DTOs.Order
{
    public class CreateOrderItemDto
    {
        [Range(1, int.MaxValue)]
        public int BookId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
