using TodoAPI.Services;
using TodoAPI.Models;
using Xunit;

namespace TodoAPI.Tests;

public class TodoServicesTests
{
    [Fact]
    public void GetAll_ShouldReturnAllTodoItems()
    {
        // Arrange
        var service = new TodoServices();

        // Act
        var todos = service.GetAll();

        // Assert
        Assert.NotEmpty(todos);
    }
    
    [Fact]
    public void Get_ShouldReturnCorrectTodoItem()
    {
        // Arrange
        var service = new TodoServices();
        var expectedTodo = new TodoItem { Id = 1, Title = "Buy Groceries", IsComplete = false };

        // Act
        var todo = service.Get(1);

        // Assert
        Assert.NotNull(todo);
        Assert.Equal(expectedTodo.Id, todo?.Id);
        Assert.Equal(expectedTodo.Title, todo?.Title);
    }
    [Fact]
    public void Get_ShouldReturnNullForNonExistentTodoItem()
    {
        // Arrange
        var service = new TodoServices();

        // Act
        var todo = service.Get(999);

        // Assert
        Assert.Null(todo);
    }

    [Fact]
    public void Add_ShouldAddTodoItemAndAssignNextId()
    {
        // Arrange
        var service = new TodoServices();
        var newTodo = new TodoItem { Title = "Test Todo", IsComplete = false };

        // Act
        service.Add(newTodo);
        var allTodos = service.GetAll();

        // Assert
        Assert.Equal(3, newTodo.Id); // <-- Added right into your existing test
        Assert.Contains(allTodos, t => t.Title == "Test Todo");
    }

    [Fact]
    public void Add_WhenListIsEmpty_ShouldAssignIdOne()
    {
        // Arrange
        var service = new TodoServices();
        service.Delete(1);
        service.Delete(2);
        var newTodo = new TodoItem { Title = "First After Clear", IsComplete = false };

        // Act
        service.Add(newTodo);

        // Assert
        Assert.Equal(1, newTodo.Id);
    }

    [Fact]
    public void Update_ShouldUpdateTodoItem()
    {
        // Arrange
        var service = new TodoServices();
        var todoToUpdate = new TodoItem { Id = 1, Title = "Updated Todo", IsComplete = true };

        // Act
        service.Update(todoToUpdate);
        var updatedTodo = service.Get(1);

        // Assert
        Assert.NotNull(updatedTodo);
        Assert.Equal(todoToUpdate.Title, updatedTodo?.Title);
        Assert.Equal(todoToUpdate.IsComplete, updatedTodo?.IsComplete);
    }
    
    [Fact]
    public void Update_NonExistentId_ShouldLeaveListUnchanged()
    {
        // Arrange
        var service = new TodoServices();
        var ghostTodo = new TodoItem { Id = 999, Title = "Ghost", IsComplete = true };

        // Act
        service.Update(ghostTodo);

        // Assert
        Assert.Null(service.Get(999));
        Assert.Equal(2, service.GetAll().Count());
    }

    [Fact]
    public void Delete_ShouldRemoveTodoItem()
    {
        // Arrange
        var service = new TodoServices();

        // Act
        service.Delete(1);
        var allTodos = service.GetAll();

        // Assert
        Assert.Null(service.Get(1));
        Assert.DoesNotContain(allTodos, t => t.Id == 1);
    }
    
    [Fact]
    public void Delete_NonExistentId_ShouldLeaveListUnchanged()
    {
        // Arrange
        var service = new TodoServices();

        // Act
        service.Delete(999);

        // Assert
        Assert.Equal(2, service.GetAll().Count());
    }
}
