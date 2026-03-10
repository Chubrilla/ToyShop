namespace ToyShop.Models
{
    public enum OrderStatus
    {
        PendingAssembly = 1, //В ожидании сборки
        Assembling = 2, //Сборка
        Shipped = 3, //Готов к отправке
        Delivered = 4, //Доставлено
        Cancelled = 5 //Отменено
    }
    public class Order
    {
        public int Id { get; set; }
        
        public int ClientId { get; set; }
        public Client Client { get; set; }

        public int ToyId { get; set; }
        public Toy Toy { get; set; }

        public int Quantity { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.PendingAssembly;
    }
}
