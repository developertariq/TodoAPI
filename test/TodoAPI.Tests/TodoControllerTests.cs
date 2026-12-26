using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TodoAPI.Controllers;
using TodoAPI.Models;
using TodoAPI.Services;
using TodoAPI.DTOs;
using Xunit;

namespace TodoAPI.Tests;

public class TodoControllerTests
{
    private readonly Mock<ITodoService> _mockService;
    private readonly TodoController _controller;

    public TodoControllerTests()
    {
        _mockService = new Mock<ITodoService>();
        _controller = new TodoController(_mockService.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithTodos()
    {
        var fakeTodos = new List<TodoItem>
        {
            new TodoItem { Id = 1, Title = "Mock Task 1", IsComplete = false },
            new TodoItem { Id = 2, Title = "Mock Task 2", IsComplete = true }
        };
        _mockService.Setup(s => s.GetAllAsync()).ReturnsAsync(fakeTodos);

        var result = await _controller.GetAll();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var items = Assert.IsAssignableFrom<IEnumerable<TodoResponse>>(okResult.Value);
        Assert.Equal(2, items.Count());
    }

    [Fact]
    public async Task Get_ExistingId_ReturnsOkWithTodo()
    {
        var fakeTodo = new TodoItem { Id = 1, Title = "Mock Task", IsComplete = false };
        _mockService.Setup(s => s.GetAsync(1)).ReturnsAsync(fakeTodo);

        var result = await _controller.Get(1);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var todo = Assert.IsType<TodoResponse>(okResult.Value);
        Assert.Equal(1, todo.Id);
    }

    [Fact]
    public async Task Get_NonExistentOrBoundaryId_ReturnsNotFound()
    {
        _mockService.Setup(s => s.GetAsync(999)).ReturnsAsync((TodoItem?)null);

        var result = await _controller.Get(999);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Create_ValidTodo_ReturnsCreatedAtAction()
    {
        var newTodo = new CreateTodoRequest { Title = "Write async Moq tests", IsComplete = false };
        _mockService.Setup(s => s.AddAsync(It.IsAny<TodoItem>()))
                    .Callback<TodoItem>(item => item.Id = 10)
                    .Returns(Task.FromResult(new TodoItem { Id = 10, Title = newTodo.Title, IsComplete = newTodo.IsComplete }));

        var result = await _controller.Create(newTodo);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(TodoController.Get), createdResult.ActionName);
        var createdTodo = Assert.IsType<TodoResponse>(createdResult.Value);
        Assert.Equal(10, createdTodo.Id);
        Assert.Equal("Write async Moq tests", createdTodo.Title);
        _mockService.Verify(s => s.AddAsync(It.Is<TodoItem>(t => t.Title == "Write async Moq tests" && !t.IsComplete)), Times.Once);
    }

    [Fact]
    public async Task Update_ValidTodo_ReturnsNoContent()
    {
        var updated = new UpdateTodoRequest { Title = "Updated Task", IsComplete = true };
        _mockService.Setup(s => s.UpdateAsync(It.IsAny<TodoItem>())).ReturnsAsync(true);


        var result = await _controller.Update(1, updated);

        Assert.IsType<NoContentResult>(result);
        _mockService.Verify(s => s.UpdateAsync(It.Is<TodoItem>(t => t.Id == 1 && t.Title == "Updated Task" && t.IsComplete)), Times.Once);
    }

    [Fact]
    public async Task Update_UsesIdFromRoute()
    {
        var request = new UpdateTodoRequest { Title = "Updated", IsComplete = true };
        _mockService.Setup(s => s.UpdateAsync(It.IsAny<TodoItem>())).ReturnsAsync(true);

        var result = await _controller.Update(7, request);

        Assert.IsType<NoContentResult>(result);
        _mockService.Verify(s => s.UpdateAsync(
            It.Is<TodoItem>(t => t.Id == 7 && t.Title == "Updated" && t.IsComplete)),
            Times.Once);
    }

    [Fact]
    public async Task Update_NonExistentId_ReturnsNotFound()
    {
        var request = new UpdateTodoRequest { Title = "Ghost", IsComplete = true };
        _mockService.Setup(s => s.UpdateAsync(It.IsAny<TodoItem>())).ReturnsAsync(false);


        var result = await _controller.Update(999, request);

        Assert.IsType<NotFoundResult>(result);
        _mockService.Verify(s => s.UpdateAsync(It.IsAny<TodoItem>()), Times.Once);
    }

    [Fact]
    public async Task Delete_ExistingId_ReturnsNoContent()
    {
        _mockService.Setup(s => s.DeleteAsync(1)).ReturnsAsync(true);

        var result = await _controller.Delete(1);

        Assert.IsType<NoContentResult>(result);
        _mockService.Verify(s => s.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task Delete_NonExistentOrBoundaryId_ReturnsNotFound()
    {
        _mockService.Setup(s => s.DeleteAsync(999)).ReturnsAsync(false);

        var result = await _controller.Delete(999);

        Assert.IsType<NotFoundResult>(result);
        _mockService.Verify(s => s.DeleteAsync(999), Times.Once);
    }
}