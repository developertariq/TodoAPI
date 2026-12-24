using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using TodoAPI.Controllers;
using TodoAPI.Models;
using TodoAPI.Services;
using Xunit;

namespace TodoAPI.Tests;

public class TodoControllerTests
{
    [Fact]
    public void GetAll_ReturnsOkWithTodos()
    {
        // Arrange
        var controller = new TodoController(new TodoServices());

        // Act
        var result = controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var items = Assert.IsAssignableFrom<IEnumerable<TodoItem>>(okResult.Value);
        Assert.Equal(2, items.Count());
    }

    [Fact]
    public void Get_ExistingId_ReturnsOkWithTodo()
    {
        // Arrange
        var controller = new TodoController(new TodoServices());

        // Act
        var result = controller.Get(1);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var todo = Assert.IsType<TodoItem>(okResult.Value);
        Assert.Equal(1, todo.Id);
    }

    [Fact]
    public void Get_NonExistentId_ReturnsNotFound()
    {
        // Arrange
        var controller = new TodoController(new TodoServices());

        // Act
        var result = controller.Get(999);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public void Create_ValidTodo_ReturnsCreatedAtActionResult()
    {
        // Arrange
        var controller = new TodoController(new TodoServices());
        var newTodo = new TodoItem { Title = "Write xUnit tests", IsComplete = false };

        // Act
        var result = controller.Create(newTodo);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(TodoController.Get), createdResult.ActionName);
        var createdTodo = Assert.IsType<TodoItem>(createdResult.Value);
        Assert.Equal("Write xUnit tests", createdTodo.Title);
        Assert.Equal(3, createdTodo.Id);
    }

    [Fact]
    public void Update_ValidTodo_ReturnsNoContent()
    {
        // Arrange
        var controller = new TodoController(new TodoServices());
        var updated = new TodoItem { Id = 1, Title = "Updated", IsComplete = true };

        // Act
        var result = controller.Update(1, updated);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public void Update_IdMismatch_ReturnsBadRequest()
    {
        // Arrange
        var controller = new TodoController(new TodoServices());
        var updated = new TodoItem { Id = 2, Title = "Mismatch", IsComplete = true };

        // Act
        var result = controller.Update(1, updated);

        // Assert
        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public void Update_NonExistentId_ReturnsNotFound()
    {
        // Arrange
        var controller = new TodoController(new TodoServices());
        var updated = new TodoItem { Id = 999, Title = "Missing", IsComplete = true };

        // Act
        var result = controller.Update(999, updated);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public void Delete_ExistingId_ReturnsNoContent()
    {
        // Arrange
        var controller = new TodoController(new TodoServices());

        // Act
        var result = controller.Delete(1);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public void Delete_NonExistentId_ReturnsNotFound()
    {
        // Arrange
        var controller = new TodoController(new TodoServices());

        // Act
        var result = controller.Delete(999);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }
    
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_MissingOrBlankTitle_ReturnsBadRequest(string? invalidTitle)
    {
        // Arrange
        var controller = new TodoController(new TodoServices());
        var invalidTodo = new TodoItem { Title = invalidTitle!, IsComplete = false };

        // Act
        var result = controller.Create(invalidTodo);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Update_MissingOrBlankTitle_ReturnsBadRequest(string? invalidTitle)
    {
        // Arrange
        var controller = new TodoController(new TodoServices());
        var invalidTodo = new TodoItem { Id = 1, Title = invalidTitle!, IsComplete = true };

        // Act
        var result = controller.Update(1, invalidTodo);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Get_BoundaryIds_ReturnsNotFound(long invalidId)
    {
        // Arrange
        var controller = new TodoController(new TodoServices());

        // Act
        var result = controller.Get(invalidId);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Delete_BoundaryIds_ReturnsNotFound(long invalidId)
    {
        // Arrange
        var controller = new TodoController(new TodoServices());

        // Act
        var result = controller.Delete(invalidId);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public void Delete_SameIdTwice_ReturnsNotFoundOnSecondAttempt()
    {
        // Arrange
        var controller = new TodoController(new TodoServices());

        // Act
        var firstDelete = controller.Delete(1);
        var secondDelete = controller.Delete(1);

        // Assert
        Assert.IsType<NoContentResult>(firstDelete);
        Assert.IsType<NotFoundResult>(secondDelete);
    }

    [Fact]
    public void Update_ToggleIsCompleteBackAndForth_PersistsStateReliably()
    {
        // Arrange
        var service = new TodoServices();
        var controller = new TodoController(service);

        // Act 1: Toggle false -> true
        var markComplete = new TodoItem { Id = 1, Title = "Buy Groceries", IsComplete = true };
        var firstUpdate = controller.Update(1, markComplete);

        // Assert 1
        Assert.IsType<NoContentResult>(firstUpdate);
        Assert.True(service.Get(1)?.IsComplete);

        // Act 2: Toggle true -> false
        var markIncomplete = new TodoItem { Id = 1, Title = "Buy Groceries", IsComplete = false };
        var secondUpdate = controller.Update(1, markIncomplete);

        // Assert 2
        Assert.IsType<NoContentResult>(secondUpdate);
        Assert.False(service.Get(1)?.IsComplete);
    }
}
