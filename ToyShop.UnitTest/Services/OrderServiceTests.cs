using FluentAssertions;
using Moq;
using ToyShop.DTOs;
using ToyShop.Models;
using ToyShop.Repositories;
using ToyShop.Services;
using Xunit;

namespace ToyShop.UnitTest.Services;

public class OrderServiceTests
{
    private readonly Mock<IRepository<Order>> _orderRepoMock = new();
    private readonly Mock<IRepository<Toy>> _toyRepoMock = new();
    private readonly Mock<IRepository<Client>> _clientRepoMock = new();
    private readonly OrderService _sut;

    public OrderServiceTests()
    {
        _sut = new OrderService(_orderRepoMock.Object, _toyRepoMock.Object, _clientRepoMock.Object);
    }

    [Fact]
    public void Create_DecreasesStok()
    {
        // Arrange
        var dto = new CreateOrderDTO { ClientId = 1, ToyId = 10, Quantity = 5 };

        var toy = new Toy { Id = 10, StockQuantity = 3 }; // меньше, чем нужно

        _clientRepoMock.Setup(r => r.GetById(1)).Returns(new Client());
        _toyRepoMock.Setup(r => r.GetById(10)).Returns(toy);

        // Act + Assert
        var action = () => _sut.CreateOrder(dto);

        action.Should().Throw<InvalidOperationException>()
              .WithMessage("*Недостаточно товара на складе*");
    }

    [Fact]
    public void Create_Throws_WhenLowStock()
    {
        // Arrange
        var dto = new CreateOrderDTO { ClientId = 7, ToyId = 42, Quantity = 2 };

        var toy = new Toy { Id = 42, StockQuantity = 10 };
        var client = new Client { Id = 7 };

        _clientRepoMock.Setup(r => r.GetById(7)).Returns(client);
        _toyRepoMock.Setup(r => r.GetById(42)).Returns(toy);

        // Act
        _sut.CreateOrder(dto);

        // Assert
        toy.StockQuantity.Should().Be(8);                  // 10 - 2
        _toyRepoMock.Verify(r => r.Update(toy), Times.Once);
        _orderRepoMock.Verify(r => r.Add(It.IsAny<Order>()), Times.Once);
    }
}