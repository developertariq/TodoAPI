using TodoAPI.Services;
using TodoAPI.Models;
using Xunit;
namespace TodoAPI.Tests;

public class TodoServicesTests
{
    [Fact]
    public void GetAll_ShouldReturnAllTodoItems()
    {
        var service = new TodoServices();
        var todos = service.GetAll();
        Assert.NotEmpty(todos);
    }
    
    [Fact]
    public void Get_ShouldReturnCorrectTodoItem()
    {        
        var service = new TodoServices();
        var expectedTodo = new TodoItem { Id = 1, Title = "Buy Groceries", IsComplete = false };
        var todo = service.Get(1);
        Assert.NotNull(todo);
        Assert.Equal(expectedTodo.Id, todo?.Id);
        Assert.Equal(expectedTodo.Title, todo?.Title);
    }
    [Fact]
    public void Get_ShouldReturnNullForNonExistentTodoItem()
    {        
        var service = new TodoServices();
        var todo = service.Get(999);
        Assert.Null(todo);
    }

    [Fact]
    public void Add_ShouldAddTodoItemAndAssignNextId()
    {        
        var service = new TodoServices();
        var newTodo = new TodoItem { Title = "Test Todo", IsComplete = false };
        service.Add(newTodo);
        var allTodos = service.GetAll();
        Assert.Equal(3, newTodo.Id); // <-- Added right into your existing test
        Assert.Contains(allTodos, t => t.Title == "Test Todo");
    }

    [Fact]
    public void Add_WhenListIsEmpty_ShouldAssignIdOne()
    {        
        var service = new TodoServices();
        service.Delete(1);
        service.Delete(2);
        var newTodo = new TodoItem { Title = "First After Clear", IsComplete = false };
        service.Add(newTodo);
        Assert.Equal(1, newTodo.Id);
    }

    [Fact]
    public void Update_ShouldUpdateTodoItem()
    {        
        var service = new TodoServices();
        var todoToUpdate = new TodoItem { Id = 1, Title = "Updated Todo", IsComplete = true };
        service.Update(todoToUpdate);
        var updatedTodo = service.Get(1);
        Assert.NotNull(updatedTodo);
        Assert.Equal(todoToUpdate.Title, updatedTodo?.Title);
        Assert.Equal(todoToUpdate.IsComplete, updatedTodo?.IsComplete);
    }
    
    [Fact]
    public void Update_NonExistentId_ShouldLeaveListUnchanged()
    {        
        var service = new TodoServices();
        var ghostTodo = new TodoItem { Id = 999, Title = "Ghost", IsComplete = true };
        service.Update(ghostTodo);
        Assert.Null(service.Get(999));
        Assert.Equal(2, service.GetAll().Count());
    }

    [Fact]
    public void Delete_ShouldRemoveTodoItem()
    {        
        var service = new TodoServices();
        service.Delete(1);
        var allTodos = service.GetAll();
        Assert.Null(service.Get(1));
        Assert.DoesNotContain(allTodos, t => t.Id == 1);
    }
    
    [Fact]
    public void Delete_NonExistentId_ShouldLeaveListUnchanged()
    {        
        var service = new TodoServices();
        service.Delete(999);
        Assert.Equal(2, service.GetAll().Count());
    }
}
