using TodoAPI.Models;

namespace TodoAPI.Services
{
    public interface ITodoService
    {
        Task<IEnumerable<TodoItem>> GetAllAsync();
        Task<TodoItem?> GetAsync(long id);
        Task<TodoItem> AddAsync(TodoItem todoItem);
        Task<bool> UpdateAsync(TodoItem todoItem);
        Task<bool> DeleteAsync(long id);
    }
}