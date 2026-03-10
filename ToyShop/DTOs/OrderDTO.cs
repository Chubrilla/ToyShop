using ToyShop.Models;

namespace ToyShop.DTOs
{
    public class OrderDTO
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public int ToyId { get; set; }
        public int Quantity { get; set; }
        public OrderStatus Status { get; set; }
    }

    public class CreateOrderDTO
    {
        public int ClientId { get; set; }
        public int ToyId { get; set; }
        public int Quantity { get; set; }
    }

    public class UpdateOrderDTO
    {
        public OrderStatus Status { get; set; }
    }
}

