using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using ToyShop.DTOs;
using ToyShop.Models;
using ToyShop.Repositories;
using ToyShop.Services;

namespace ToyShop.UnitTest.Services
{
    public class ClientServiceTests
    {
        private readonly Mock<IRepository<Client>> _mock;
        private readonly ClientService _service;

        public ClientServiceTests()
        {
            _mock = new Mock<IRepository<Client>>();
            _service = new ClientService(_mock.Object);
        }

        // Проверяем, что при создании клиента все поля из DTO правильно сохраняются
        [Fact]
        public void Create_saves_client_correctly()
        {
            var data = new CreateClientDTO
            {
                FirstName = "Анна",
                LastName = "Иванова",
                Email = "anna@example.com",
                Phone = "+79161234567",
                Address = "Москва, Ленина 10"
            };
            Client? saved = null;
            _mock.Setup(r => r.Add(It.IsAny<Client>())).Callback<Client>(c => saved = c);

            _service.CreateClient(data);

            saved.Should().NotBeNull();
            saved!.FirstName.Should().Be("Анна");
            saved.Email.Should().Be("anna@example.com");

            _mock.Verify(r => r.Add(It.IsAny<Client>()), Times.Once());
        }

        //Проверяем,что список клиентов правильно превращается в Dto
        [Fact]
        public void GetAll_returns_clients_list()
        {
            var fakeData = new List<Client>
        {
            new() { Id = 1, FirstName = "Максим", LastName = "Петров", Email = "max@p.ru" },
            new() { Id = 2, FirstName = "Лиза", LastName = "Курпова",   Email = "lisa@sova.ru" }
        };

            _mock.Setup(r => r.GetAll()).Returns(fakeData);

            var list = _service.GetAllClients();

            list.Should().HaveCount(2);
            list.Should().Contain(c => c.FirstName == "Максим");
        }

        // Проверяем, что по существующему id возвращается правильный клиент
        [Fact]
        public void GetById_finds_client()
        {
            var client = new Client { Id = 7, FirstName = "Павел", Email = "pavel@ya.ru" };
            _mock.Setup(r => r.GetById(7)).Returns(client);

            var found = _service.GetClientById(7);

            found.Should().NotBeNull();
            found!.FirstName.Should().Be("Павел");
        }

        // Проверяем, что если клиента нет — возвращается null
        [Fact]
        public void GetById_returns_null_if_not_found()
        {
            _mock.Setup(r => r.GetById(999)).Returns((Client?)null);

            var result = _service.GetClientById(999);

            result.Should().BeNull();
        }

        // Проверяем, что существующий клиент обновляется новыми данными
        [Fact]
        public void Update_changes_client_data()
        {
            var client = new Client { Id = 4, FirstName = "Ольга", Email = "old@email.com" };
            var newData = new UpdateClientDTO { FirstName = "Ольга", Email = "new@email.com" };

            _mock.Setup(r => r.GetById(4)).Returns(client);

            _service.UpdateClient(4, newData);

            client.Email.Should().Be("new@email.com");
            _mock.Verify(r => r.Update(client), Times.Once());
        }

        // Проверяем, что при обновлении несуществующего клиента ничего не происходит
        [Fact]
        public void Update_does_nothing_if_client_not_found()
        {
            _mock.Setup(r => r.GetById(888)).Returns((Client?)null);

            _service.UpdateClient(888, new UpdateClientDTO { FirstName = "Test" });

            _mock.Verify(r => r.Update(It.IsAny<Client>()), Times.Never());
        }

        // Проверяем, что удаление вызывает правильный метод репозитория
        [Fact]
        public void Delete_removes_client()
        {
            var client = new Client { Id = 10 };
            _mock.Setup(r => r.GetById(10)).Returns(client);

            _service.DeleteClient(10);

            _mock.Verify(r => r.Delete(10), Times.Once());
        }
    }
}
