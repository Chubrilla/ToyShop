using ToyShop.DTOs;
using ToyShop.Models;
using ToyShop.Repositories;

namespace ToyShop.Services
{
    public class OrderService
    {
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<Toy> _toyRepository;
        private readonly IRepository<Client> _clientRepository;

        public OrderService(
            IRepository<Order> orderRepository,
            IRepository<Toy> toyRepository,
            IRepository<Client> clientRepository)
        {
            _orderRepository = orderRepository;
            _toyRepository = toyRepository;
            _clientRepository = clientRepository;
        }

        //Create
        public void CreateOrder(CreateOrderDTO dto)
        {
            // Проверяем существование клиента и игрушки
            var client = _clientRepository.GetById(dto.ClientId);
            var toy = _toyRepository.GetById(dto.ToyId);

            if (client == null)
                throw new ArgumentException("Клиент не найден");
            if (toy == null)
                throw new ArgumentException("Игрушка не найдена");
            if (toy.StockQuantity < dto.Quantity)
                throw new InvalidOperationException("Недостаточно товара на складе");

            // Создаем заказ
            var order = new Order
            {
                ClientId = dto.ClientId,
                ToyId = dto.ToyId,
                Quantity = dto.Quantity,
                Status = OrderStatus.PendingAssembly
            };

            // Уменьшаем количество на складе
            toy.StockQuantity -= dto.Quantity;
            _toyRepository.Update(toy);

            _orderRepository.Add(order);
        }

        //Read 
        public List<OrderDTO> GetAllOrders()
        {
            var orders = _orderRepository.GetAll();
            return orders.Select(o => new OrderDTO
            {
                Id = o.Id,
                ClientId = o.ClientId,
                ToyId = o.ToyId,
                Quantity = o.Quantity,
                Status = o.Status
            }).ToList();
        }

        //Read Id
        public OrderDTO? GetOrderById(int id)
        {
            var order = _orderRepository.GetById(id);
            if (order == null) return null;

            return new OrderDTO
            {
                Id = order.Id,
                ClientId = order.ClientId,
                ToyId = order.ToyId,
                Quantity = order.Quantity,
                Status = order.Status
            };
        }

        public List<OrderDTO> GetOrdersByClientId(int clientId)
        {
            var allOrders = _orderRepository.GetAll();
            var clientOrders = allOrders
                .Where(o => o.ClientId == clientId)
                .Select(o => new OrderDTO
                {
                    Id = o.Id,
                    ClientId = o.ClientId,
                    ToyId = o.ToyId,
                    Quantity = o.Quantity,
                    Status = o.Status
                }).ToList();

            return clientOrders;
        }

        //Изменяем статус
        public void UpdateOrderStatus(int id, UpdateOrderDTO dto)
        {
            var order = _orderRepository.GetById(id);
            if (order != null)
            {
                // Проверяем, что статус допустимый
                var allowedStatuses = new[] { "В ожидании сборки", "Собран", "Отправлен", "Доставлен", "Отменен" };
                if (order == null)
                    throw new ArgumentException("Заказ не найден");

                order.Status = dto.Status;
                _orderRepository.Update(order);
            }
        }

        //Delete order
        public void DeleteOrder(int id)
        {
            var order = _orderRepository.GetById(id);
            if (order != null)
            {
                // Возвращаем товар на склад
                var toy = _toyRepository.GetById(order.ToyId);
                if (toy != null)
                {
                    toy.StockQuantity += order.Quantity;
                    _toyRepository.Update(toy);
                }

                _orderRepository.Delete(id);
            }
        }
    }
}

