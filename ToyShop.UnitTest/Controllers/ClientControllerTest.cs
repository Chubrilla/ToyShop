//using FluentAssertions;
//using Microsoft.AspNetCore.Mvc;
//using Moq;
//using ToyShop.Controllers.Api;
//using ToyShop.DTOs;
//using ToyShop.Models;
//using ToyShop.Repositories;
//using ToyShop.Services;
//using Xunit;
//
//namespace ToyShop.Tests;
//
//public class ClientsControllerTests
//{
//    private readonly Mock<IRepository<Client>> _mockRepo;
//    private readonly ClientService _service;
//    private readonly ClientsController _controller;
//
//    public ClientsControllerTests()
//    {
//        _mockRepo = new Mock<IRepository<Client>>();
//        _service = new ClientService(_mockRepo.Object);   // ← реальный сервис!
//        _controller = new ClientsController (_service);
//    }
//
//    // Проверяем, что GetClients возвращает Ok со списком клиентов
//    [Fact]
//    public void GetClients_returns_ok_with_list()
//    {
//        // Подготовка
//        var fakeClients = new List<ClientDTO>
//        {
//            new() { Id = 1, FirstName = "Анна", Email = "a@example.com" },
//            new() { Id = 2, FirstName = "Максим",  Email = "m@example.com" }
//        };
//
//        _mockRepo.Setup(s => s.GetAll()).Returns(new List<Client>());
//
//        // Действие
//        var result = _controller.GetClients();
//
//        // Проверки
//        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
//        okResult.Value.Should().BeEquivalentTo(fakeClients);
//    }
//
//    // Проверяем, что GetClient возвращает Ok, если клиент найден
//    [Fact]
//    public void GetClient_returns_ok_when_found()
//    {
//        var client = new ClientDTO { Id = 42, FirstName = "Павел", Email = "p@ya.ru" };
//
//        _mockRepo.Setup(s => s.GetById(42)).Returns(client);
//
//        var result = _controller.GetClient(42);
//
//        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
//        okResult.Value.Should().BeEquivalentTo(client);
//    }
//
//    // Проверяем, что GetClient возвращает NotFound, если клиента нет
//    [Fact]
//    public void GetClient_returns_not_found_when_missing()
//    {
//        _mockRepo.Setup(s => s.GetClientById(999)).Returns((ClientDTO?)null);
//
//        var result = _controller.GetClient(999);
//
//        result.Should().BeOfType<NotFoundResult>();
//    }
//
//    // Проверяем создание клиента → возвращает CreatedAtAction
//    [Fact]
//    public void CreateClient_returns_created()
//    {
//        var input = new CreateClientDTO
//        {
//            FirstName = "Олег",
//            LastName = "Морозов",
//            Email = "oleg.m@mail.ru",
//            Phone = "+79165554433",
//            Address = "Санкт-Питербург"
//        };
//
//        // Имитируем, что сервис создал клиента с Id=15
//        _mockRepo.Setup(s => s.CreateClient(input));  // ничего не возвращает
//
//        var result = _controller.CreateClient(input);
//
//        var createdResult = result.Should().BeOfType<CreatedAtActionResult>().Subject;
//
//        createdResult.ActionName.Should().Be(nameof(ClientsController.GetClient));
//        createdResult.RouteValues!["id"].Should().Be(0);  // в твоём коде сейчас 0
//        createdResult.Value.Should().Be(input);
//    }
//
//    // Проверяем обновление → NoContent при успехе
//    [Fact]
//    public void UpdateClient_returns_no_content_when_exists()
//    {
//        var update = new UpdateClientDTO { FirstName = "Новое имя", Email = "new@email.com" };
//
//        var existing = new ClientDTO { Id = 5 };  // просто чтобы не null
//        _mockRepo.Setup(s => s.GetClientById(5)).Returns(existing);
//        _mockRepo.Setup(s => s.UpdateClient(5, update));
//
//        var result = _controller.UpdateClient(5, update);
//
//        result.Should().BeOfType<NoContentResult>();
//    }
//
//    // Проверяем обновление → NotFound, если клиента нет
//    [Fact]
//    public void UpdateClient_returns_not_found_when_missing()
//    {
//        _mockRepo.Setup(s => s.GetClientById(777)).Returns((ClientDTO?)null);
//
//        var result = _controller.UpdateClient(777, new UpdateClientDTO());
//
//        result.Should().BeOfType<NotFoundResult>();
//    }
//
//    // Проверяем удаление → NoContent при успехе
//    [Fact]
//    public void DeleteClient_returns_no_content_when_exists()
//    {
//        var client = new ClientDTO { Id = 10 };
//        _mockRepo.Setup(s => s.GetClientById(10)).Returns(client);
//        _mockRepo.Setup(s => s.DeleteClient(10));
//
//        var result = _controller.DeleteClient(10);
//
//        result.Should().BeOfType<NoContentResult>();
//    }
//}