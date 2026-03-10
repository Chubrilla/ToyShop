using FluentAssertions;
using Moq;
using ToyShop.DTOs;
using ToyShop.Models;
using ToyShop.Repositories;
using ToyShop.Services;
using Xunit;

namespace ToyShop.UnitTest.Services;

public class ToyServiceTests
{
    private readonly Mock<IRepository<Toy>> _toyRepoMock;
    private readonly ToyService _sut;   // Объект который мы тестируем

    public ToyServiceTests()
    {
        // Подготавливаем "поддельный" репозиторий
        _toyRepoMock = new Mock<IRepository<Toy>>();
        _sut = new ToyService(_toyRepoMock.Object);
    }

    [Fact]
    public void CreateToy_ReturnsDtoWithId()
    {
        var dto = new CreateToyDTO
        {
            Name = "LEGO Classic",
            Price = 89.99m,
            StockQuantity = 50
        };

        Toy? capturedToy = null;

        _toyRepoMock
            .Setup(r => r.Add(It.IsAny<Toy>()))
            .Callback<Toy>(toy =>
            {
                toy.Id = 100 + new Random().Next(1,1000);
                capturedToy = toy;
            });

        // Act выполняем действие, которое хотим протестировать
        var result = _sut.CreateToy(dto);

        // Assert проверка результата
        result.Should().NotBeNull("сервис должен всегда возвращать объект");
        result.Id.Should().BeGreaterThan(0, "после добавления в БД должен появиться Id > 0");   
        result.Name.Should().Be(dto.Name);
        result.Price.Should().Be(dto.Price);

        //Проверяется получил ли репозиторий правильный объект
        capturedToy.Should().NotBeNull("метод Add должен был быть вызван");
        capturedToy!.Name.Should().Be(dto.Name);
        //Проверяем, что метод был вызван один раз
        _toyRepoMock.Verify(r => r.Add(It.IsAny<Toy>()), Times.Once());
    }

    [Fact]
    public void GetToyById_NotFound_ReturnsNull()
    {
        // Arrange исситируется ситуация, когда игрушки с таким id нет
        _toyRepoMock.Setup(r => r.GetById(999)).Returns((Toy?)null);

        // Act 
        var result = _sut.GetToyById(999);

        // Assert ожидаемый ответ null
        result.Should().BeNull();
    }

    [Fact]
    public void GetAllToys_ReturnsMappedDtos()
    {
        // Arrange создаём тестовые данные, которые якобы лежат в базе
        var toys = new List<Toy>
        {
            new() { Id = 1, Name = "Teddy Bear", Price = 19.99m, StockQuantity = 12 },
            new() { Id = 2, Name = "Puzzle 500", Price = 14.50m, StockQuantity = 8 }
        };

        //Говорим моку, что GetAll должен вернуть наш тестовый список
        _toyRepoMock.Setup(r => r.GetAll()).Returns(toys);

        // Act Получаем список через сервис
        var resultDtos = _sut.GetAllToys();

        // Проверяем наличие конкретной игрушки по ключевым полям
        resultDtos.Should().Contain(dto =>
            dto.Id == 1 &&
            dto.Name == "Teddy Bear" &&
            dto.Price == 19.99m,
            "должна вернуться игрушка Teddy Bear с правильной ценой"
        );

        // Assert проверяет, что получили правильное количество правильных данных
        resultDtos.Should().HaveCount(2, "должно вернуться столько же элементов, сколько в базе");
        resultDtos.Should().Contain(dto => 
            dto.Id == 1 &&
            dto.Name == "Teddy Bear" &&
            dto.Price == 19.99m);
    }
}