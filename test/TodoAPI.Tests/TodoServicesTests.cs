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
            new TodoItem { Title = "Test Todo 1", IsComplete = false },
            new TodoItem { Title = "Test Todo 2", IsComplete = false }
        );
        await context.SaveChangesAsync();
        var service = new TodoService(context);

        var result = await service.GetAllAsync();

        Assert.NotEmpty(result);
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task Get_ShouldReturnCorrectTodoItem()
    {
        using var context = CreateInMemoryContext();
        var seeded = new TodoItem { Title = "Test Todo 1", IsComplete = false };
        context.TodoItems.Add(seeded);
        await context.SaveChangesAsync();
        var service = new TodoService(context);

        var result = await service.GetAsync(seeded.Id);

        Assert.NotNull(result);
        Assert.Equal(seeded.Id, result?.Id);
        Assert.Equal(seeded.Title, result?.Title);
    }
    [Fact]
    public async Task Get_ShouldReturnNullForNonExistentTodoItem()
    {
        using var context = CreateInMemoryContext();
        var service = new TodoService(context);

        var result = await service.GetAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task Add_ShouldAddTodoItemAndAssignNextId()
    {
        using var context = CreateInMemoryContext();        
        context.TodoItems.Add(new TodoItem { Title = "First Todo", IsComplete = false });
        await context.SaveChangesAsync();
        var service = new TodoService(context);
        var secondTodo = new TodoItem { Title = "Second Todo", IsComplete = false };
        await service.AddAsync(secondTodo);

        var result = await service.GetAllAsync();

        Assert.Equal(2, secondTodo.Id);
        Assert.Contains(result, t => t.Title == "First Todo");
        Assert.Contains(result, t => t.Title == "Second Todo");
    }
    
    [Fact]
    public async Task Add_WhenListIsEmpty_ShouldAssignIdOne()
    {
        using var context = CreateInMemoryContext();
        var service = new TodoService(context);

        var newTodo = new TodoItem { Title = "First Item", IsComplete = false };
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

        var result = await service.UpdateAsync(todoToUpdate);
        Assert.True(result);
    }

    [Fact]
    public async Task Update_NonExistentId_ShouldLeaveListUnchanged()
    {
        using var context = CreateInMemoryContext();
        var service = new TodoService(context);
        var ghostTodo = new TodoItem { Id = 999, Title = "Ghost", IsComplete = true };

        var result = await service.UpdateAsync(ghostTodo);
        Assert.False(result);
        Assert.Null(await service.GetAsync(999));
    }

    [Fact]
    public async Task Delete_ShouldRemoveTodoItem()
    {
        using var context = CreateInMemoryContext();
        var seeded = new TodoItem { Title = "Test Task", IsComplete = false };
        context.TodoItems.Add(seeded);
        await context.SaveChangesAsync();
        var service = new TodoService(context);

        var result = await service.DeleteAsync(seeded.Id);
        var allTodos = await service.GetAllAsync();

        Assert.True(result);
        Assert.DoesNotContain(allTodos, t => t.Id == seeded.Id);
    }

    [Fact]
    public async Task Delete_NonExistentId_ShouldLeaveListUnchanged()
    {
        using var context = CreateInMemoryContext();
        context.TodoItems.Add(new TodoItem { Title = "Keep Me", IsComplete = false });
        await context.SaveChangesAsync();

        var service = new TodoService(context);
        var result = await service.DeleteAsync(999);
        var allTodos = await service.GetAllAsync();

        Assert.False(result);
        Assert.Single(allTodos);
    }
}
