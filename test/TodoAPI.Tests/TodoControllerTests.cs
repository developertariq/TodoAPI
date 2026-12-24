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
        var controller = new TodoController(new TodoServices());
        var result = controller.GetAll();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var items = Assert.IsAssignableFrom<IEnumerable<TodoItem>>(okResult.Value);
        Assert.Equal(2, items.Count());
    }

    [Fact]
    public void Get_ExistingId_ReturnsOkWithTodo()
    {
        var controller = new TodoController(new TodoServices());
        var result = controller.Get(1);
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var todo = Assert.IsType<TodoItem>(okResult.Value);
        Assert.Equal(1, todo.Id);
    }

    [Fact]
    public void Get_NonExistentId_ReturnsNotFound()
    {
        var controller = new TodoController(new TodoServices());
        var result = controller.Get(999);
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public void Create_ValidTodo_ReturnsCreatedAtActionResult()
    {
        var controller = new TodoController(new TodoServices());
        var newTodo = new TodoItem { Title = "Write xUnit tests", IsComplete = false };
        var result = controller.Create(newTodo);
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(TodoController.Get), createdResult.ActionName);
        var createdTodo = Assert.IsType<TodoItem>(createdResult.Value);
        Assert.Equal("Write xUnit tests", createdTodo.Title);
        Assert.Equal(3, createdTodo.Id);
    }

    [Fact]
    public void Update_ValidTodo_ReturnsNoContent()
    {
        var controller = new TodoController(new TodoServices());
        var updated = new TodoItem { Id = 1, Title = "Updated", IsComplete = true };
        var result = controller.Update(1, updated);
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public void Update_IdMismatch_ReturnsBadRequest()
    {
        var controller = new TodoController(new TodoServices());
        var updated = new TodoItem { Id = 2, Title = "Mismatch", IsComplete = true };
        var result = controller.Update(1, updated);
        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public void Update_NonExistentId_ReturnsNotFound()
    {
        var controller = new TodoController(new TodoServices());
        var updated = new TodoItem { Id = 999, Title = "Missing", IsComplete = true };
        var result = controller.Update(999, updated);
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public void Delete_ExistingId_ReturnsNoContent()
    {
        var controller = new TodoController(new TodoServices());
        var result = controller.Delete(1);
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public void Delete_NonExistentId_ReturnsNotFound()
    {
        var controller = new TodoController(new TodoServices());
        var result = controller.Delete(999);
        Assert.IsType<NotFoundResult>(result);
    }
    
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_MissingOrBlankTitle_ReturnsBadRequest(string? invalidTitle)
    {
        var controller = new TodoController(new TodoServices());
        var invalidTodo = new TodoItem { Title = invalidTitle!, IsComplete = false };
        var result = controller.Create(invalidTodo);
        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Update_MissingOrBlankTitle_ReturnsBadRequest(string? invalidTitle)
    {
        var controller = new TodoController(new TodoServices());
        var invalidTodo = new TodoItem { Id = 1, Title = invalidTitle!, IsComplete = true };
        var result = controller.Update(1, invalidTodo);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Get_BoundaryIds_ReturnsNotFound(long invalidId)
    {
        var controller = new TodoController(new TodoServices());
        var result = controller.Get(invalidId);
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Delete_BoundaryIds_ReturnsNotFound(long invalidId)
    {
        var controller = new TodoController(new TodoServices());
        var result = controller.Delete(invalidId);
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public void Delete_SameIdTwice_ReturnsNotFoundOnSecondAttempt()
    {
        var controller = new TodoController(new TodoServices());
        var firstDelete = controller.Delete(1);
        var secondDelete = controller.Delete(1);
        Assert.IsType<NoContentResult>(firstDelete);
        Assert.IsType<NotFoundResult>(secondDelete);
    }

    [Fact]
    public void Update_ToggleIsCompleteBackAndForth_PersistsStateReliably()
    {
        var service = new TodoServices();
        var controller = new TodoController(service);
        var markComplete = new TodoItem { Id = 1, Title = "Buy Groceries", IsComplete = true };
        var firstUpdate = controller.Update(1, markComplete);
        Assert.IsType<NoContentResult>(firstUpdate);
        Assert.True(service.Get(1)?.IsComplete);
        var markIncomplete = new TodoItem { Id = 1, Title = "Buy Groceries", IsComplete = false };
        var secondUpdate = controller.Update(1, markIncomplete);
        Assert.IsType<NoContentResult>(secondUpdate);
        Assert.False(service.Get(1)?.IsComplete);
    }
}
