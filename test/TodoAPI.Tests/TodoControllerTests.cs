using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TodoAPI.Controllers;
using TodoAPI.Models;
using TodoAPI.Services;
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
        var items = Assert.IsAssignableFrom<IEnumerable<TodoItem>>(okResult.Value);
        Assert.Equal(2, items.Count());
    }

    [Fact]
    public async Task Get_ExistingId_ReturnsOkWithTodo()
    {
        var fakeTodo = new TodoItem { Id = 1, Title = "Mock Task", IsComplete = false };
        _mockService.Setup(s => s.GetAsync(1)).ReturnsAsync(fakeTodo);

        var result = await _controller.Get(1);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var todo = Assert.IsType<TodoItem>(okResult.Value);
        Assert.Equal(1, todo.Id);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(999)]
    public async Task Get_NonExistentOrBoundaryId_ReturnsNotFound(long invalidId)
    {
        _mockService.Setup(s => s.GetAsync(invalidId)).ReturnsAsync((TodoItem?)null);

        var result = await _controller.Get(invalidId);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Create_ValidTodo_CallsAddAsyncAndReturnsCreatedAtAction()
    {
        var newTodo = new TodoItem { Title = "Write async Moq tests", IsComplete = false };
        _mockService.Setup(s => s.AddAsync(It.IsAny<TodoItem>()))
                    .Callback<TodoItem>(item => item.Id = 10)
                    .Returns(Task.CompletedTask);

        var result = await _controller.Create(newTodo);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(TodoController.Get), createdResult.ActionName);
        var createdTodo = Assert.IsType<TodoItem>(createdResult.Value);
        Assert.Equal(10, createdTodo.Id);
        _mockService.Verify(s => s.AddAsync(newTodo), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Create_MissingOrBlankTitle_ReturnsBadRequestWithoutCallingService(string? invalidTitle)
    {
        var invalidTodo = new TodoItem { Title = invalidTitle, IsComplete = false };

        var result = await _controller.Create(invalidTodo);

        Assert.IsType<BadRequestObjectResult>(result.Result);
        _mockService.Verify(s => s.AddAsync(It.IsAny<TodoItem>()), Times.Never);
    }

    [Fact]
    public async Task Update_ValidTodo_CallsUpdateAsyncAndReturnsNoContent()
    {
        var existing = new TodoItem { Id = 1, Title = "Old", IsComplete = false };
        var updated = new TodoItem { Id = 1, Title = "New", IsComplete = true };
        _mockService.Setup(s => s.GetAsync(1)).ReturnsAsync(existing);
        _mockService.Setup(s => s.UpdateAsync(updated)).Returns(Task.CompletedTask);


        var result = await _controller.Update(1, updated);

        Assert.IsType<NoContentResult>(result);
        _mockService.Verify(s => s.UpdateAsync(updated), Times.Once);
    }

    [Fact]
    public async Task Update_IdMismatch_ReturnsBadRequestWithoutCallingService()
    {
        var updated = new TodoItem { Id = 2, Title = "Mismatch", IsComplete = true };


        var result = await _controller.Update(1, updated);

        Assert.IsType<BadRequestResult>(result);
        _mockService.Verify(s => s.UpdateAsync(It.IsAny<TodoItem>()), Times.Never);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Update_MissingOrBlankTitle_ReturnsBadRequestWithoutCallingService(string? invalidTitle)
    {
        var invalidTodo = new TodoItem { Id = 1, Title = invalidTitle, IsComplete = true };


        var result = await _controller.Update(1, invalidTodo);

        Assert.IsType<BadRequestObjectResult>(result);
        _mockService.Verify(s => s.UpdateAsync(It.IsAny<TodoItem>()), Times.Never);
    }

    [Fact]
    public async Task Update_NonExistentId_ReturnsNotFoundWithoutCallingUpdateAsync()
    {
        var updated = new TodoItem { Id = 999, Title = "Ghost", IsComplete = true };
        _mockService.Setup(s => s.GetAsync(999)).ReturnsAsync((TodoItem?)null);


        var result = await _controller.Update(999, updated);

        Assert.IsType<NotFoundResult>(result);
        _mockService.Verify(s => s.UpdateAsync(It.IsAny<TodoItem>()), Times.Never);
    }

    [Fact]
    public async Task Delete_ExistingId_CallsDeleteAsyncAndReturnsNoContent()
    {
        var existing = new TodoItem { Id = 1, Title = "To Delete", IsComplete = false };
        _mockService.Setup(s => s.GetAsync(1)).ReturnsAsync(existing);
        _mockService.Setup(s => s.DeleteAsync(1)).Returns(Task.CompletedTask);


        var result = await _controller.Delete(1);

        Assert.IsType<NoContentResult>(result);
        _mockService.Verify(s => s.DeleteAsync(1), Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(999)]
    public async Task Delete_NonExistentOrBoundaryId_ReturnsNotFoundWithoutCallingDeleteAsync(long invalidId)
    {
        _mockService.Setup(s => s.GetAsync(invalidId)).ReturnsAsync((TodoItem?)null);


        var result = await _controller.Delete(invalidId);

        Assert.IsType<NotFoundResult>(result);
        _mockService.Verify(s => s.DeleteAsync(It.IsAny<long>()), Times.Never);
    }
}