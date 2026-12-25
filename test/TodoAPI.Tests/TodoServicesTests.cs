using TodoAPI.Services;
using TodoAPI.Models;
using TodoAPI.Data;
using Xunit;
using Microsoft.EntityFrameworkCore;
namespace TodoAPI.Tests;

public class TodoServiceTests
{
    private static TodoContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<TodoContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new TodoContext(options);
    }
    [Fact]
    public async Task GetAll_ShouldReturnAllTodoItems()
    {
        using var context = CreateInMemoryContext();
        context.TodoItems.AddRange(
            new TodoItem { Title = "Buy Groceries", IsComplete = false },
            new TodoItem { Title = "Veggie", IsComplete = false }
        );
        await context.SaveChangesAsync();
        var service = new TodoService(context);
        var todos = await service.GetAllAsync();
        Assert.NotEmpty(todos);
        Assert.Equal(2, todos.Count());
    }
    
    [Fact]
    public async Task Get_ShouldReturnCorrectTodoItem()
    {
        using var context = CreateInMemoryContext();
        var seeded = new TodoItem { Title = "Buy Groceries", IsComplete = false };
        context.TodoItems.Add(seeded);
        await context.SaveChangesAsync();
        var service = new TodoService(context);
        var todo = await service.GetAsync(seeded.Id);
        Assert.NotNull(todo);
        Assert.Equal(seeded.Id, todo?.Id);
        Assert.Equal(seeded.Title, todo?.Title);
    }
    [Fact]
    public async Task Get_ShouldReturnNullForNonExistentTodoItem()
    {        
        using var context = CreateInMemoryContext();
        var service = new TodoService(context);
        var todo = await service.GetAsync(999);
        Assert.Null(todo);
    }

    [Fact]
    public async Task Add_ShouldAddTodoItemAndAssignNextId()
    {        
        using var context = CreateInMemoryContext();
        var service = new TodoService(context);
        var newTodo = new TodoItem { Title = "Test Todo", IsComplete = false };
        await service.AddAsync(newTodo);
        var allTodos = await service.GetAllAsync();
        Assert.Equal(1, newTodo.Id);
        Assert.Contains(allTodos, t => t.Title == "Test Todo");
    }

    [Fact]
    public async Task Add_WhenListIsEmpty_ShouldAssignIdOne()
    {        
        using var context = CreateInMemoryContext();
        var service = new TodoService(context);
        await service.DeleteAsync(1);
        await service.DeleteAsync(2);
        var newTodo = new TodoItem { Title = "First After Clear", IsComplete = false };
        await service.AddAsync(newTodo);
        Assert.Equal(1, newTodo.Id);
    }

    [Fact]
    public async Task Update_ShouldUpdateTodoItem()
    {        
        using var context = CreateInMemoryContext();
        var existing = new TodoItem { Title = "Original Todo", IsComplete = false };
        context.TodoItems.Add(existing);
        await context.SaveChangesAsync();
        
        var service = new TodoService(context);
        var todoToUpdate = new TodoItem { Id = existing.Id, Title = "Updated Todo", IsComplete = true };

        await service.UpdateAsync(todoToUpdate);
        var updatedTodo = await service.GetAsync(existing.Id);

        Assert.NotNull(updatedTodo);
        Assert.Equal(todoToUpdate.Title, updatedTodo?.Title);
        Assert.Equal(todoToUpdate.IsComplete, updatedTodo?.IsComplete);
    }
    
    [Fact]
    public async Task Update_NonExistentId_ShouldLeaveListUnchanged()
    {        
        using var context = CreateInMemoryContext();
        var service = new TodoService(context);
        var ghostTodo = new TodoItem { Id = 999, Title = "Ghost", IsComplete = true };

        await service.UpdateAsync(ghostTodo);
        Assert.Null(await service.GetAsync(999));
        Assert.Empty(await service.GetAllAsync());
    }

    [Fact]
    public async Task Delete_ShouldRemoveTodoItem()
    {        
        using var context = CreateInMemoryContext();
        var service = new TodoService(context);
        await service.DeleteAsync(1);
        var allTodos = await service.GetAllAsync();
        Assert.Null(await service.GetAsync(1));
        Assert.DoesNotContain(allTodos, t => t.Id == 1);
    }
    
    [Fact]
    public async Task Delete_NonExistentId_ShouldLeaveListUnchanged()
    {        
        using var context = CreateInMemoryContext();
        var service = new TodoService(context);
        await service.DeleteAsync(999);
        Assert.Empty(await service.GetAllAsync());
    }
}
