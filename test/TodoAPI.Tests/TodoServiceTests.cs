using TodoAPI.Services;
using TodoAPI.Models;
using TodoAPI.Data;
using Xunit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
namespace TodoAPI.Tests;

public class TodoServiceTests: IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly TodoContext _context;
    private readonly TodoService _service;

    public TodoServiceTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();   

        var options = new DbContextOptionsBuilder<TodoContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new TodoContext(options);
        _context.Database.EnsureCreated();
        _service = new TodoService(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllTodoItemsOrderedById()
    {
        _context.TodoItems.AddRange(
            new TodoItem { Title = "Third Task", IsComplete = false },
            new TodoItem { Title = "Second Task", IsComplete = true },
            new TodoItem { Title = "First Task", IsComplete = false }
        );
        await _context.SaveChangesAsync();

        var todos = (await _service.GetAllAsync()).ToList();

        Assert.Equal(3, todos.Count);
        Assert.Equal("Third Task", todos[0].Title); 
        Assert.Equal("Second Task", todos[1].Title);  
        Assert.Equal("First Task", todos[2].Title);
        Assert.Equal([todos[0].Id, todos[1].Id, todos[2].Id], todos.Select(t => t.Id));
    }

    [Fact]
    public async Task GetAllAsync_WhenEmpty_ReturnsEmptyList()
    {
        var result = await _service.GetAllAsync();
        
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetAsync_ExistingId_ReturnsTodoItem()
    {
        var seeded = new TodoItem { Title = "Test Todo 1", IsComplete = false };
        _context.TodoItems.Add(seeded);
        await _context.SaveChangesAsync();

        var result = await _service.GetAsync(seeded.Id);

        Assert.NotNull(result);
        Assert.Equal(seeded.Id, result.Id);
        Assert.Equal(seeded.Title, result.Title);
    }
    
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(999)]
    public async Task GetAsync_NonExistentId_ReturnsNull(long invalidId)
    {
        var result = await _service.GetAsync(invalidId);

        Assert.Null(result);
    }

    
    [Fact]
    public async Task AddAsync_AssignsIdAndPersists()
    {
        var item = new TodoItem { Title = "Test", IsComplete = false };

        await _service.AddAsync(item);

        Assert.True(item.Id > 0);
        var loaded = await _service.GetAsync(item.Id);
        Assert.Equal("Test", loaded?.Title);
    }

    [Fact]
    public async Task UpdateAsync_ExistingItem_UpdatesAndReturnsTrue()
    {
        var existing = new TodoItem { Title = "Original Todo", IsComplete = false };
        _context.TodoItems.Add(existing);
        await _context.SaveChangesAsync();

        var updatedInput  = new TodoItem { Id = existing.Id, Title = "Updated Todo", IsComplete = true };

        var result = await _service.UpdateAsync(updatedInput);
        var loaded = await _service.GetAsync(existing.Id);

        Assert.True(result);
        Assert.NotNull(loaded);
        Assert.Equal("Updated Todo", loaded?.Title);
        Assert.True(loaded.IsComplete);
    }

    [Fact]
    public async Task UpdateAsync_NonExistentId_ReturnsFalse ()
    {        
        var ghostTodo = new TodoItem { Id = 999, Title = "Ghost", IsComplete = true };

        var result = await _service.UpdateAsync(ghostTodo);

        Assert.False(result);    
    }

    [Fact]
    public async Task DeleteAsync_ExistingId_ReturnsTrueThenNull()
    {
        var seeded = new TodoItem { Title = "Delete Me", IsComplete = false };
        _context.TodoItems.Add(seeded);
        await _context.SaveChangesAsync();

        var result = await _service.DeleteAsync(seeded.Id);

        Assert.True(result);
        var removed = await _service.GetAsync(seeded.Id);
        Assert.Null(removed);
    }

    [Fact]
    public async Task DeleteAsync_SameIdTwice_ReturnsTrueThenFalse()
    {
        var seeded = new TodoItem { Title = "Delete Me", IsComplete = false };
        _context.TodoItems.Add(seeded);
        await _context.SaveChangesAsync();

        var result1 = await _service.DeleteAsync(seeded.Id);
        var result2 = await _service.DeleteAsync(seeded.Id);

        Assert.True(result1);
        Assert.False(result2);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(999)]
    public async Task DeleteAsync_NonExistentOrBoundaryId_ReturnsFalse(long invalidId)
    {
        var result = await _service.DeleteAsync(invalidId);

        Assert.False(result);
    }
}
