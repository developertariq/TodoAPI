using Microsoft.EntityFrameworkCore;
using TodoAPI.Data;
using TodoAPI.Models;

namespace TodoAPI.Services
{
    public class TodoService : ITodoService
    {
        private readonly TodoContext _context;
        public TodoService(TodoContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TodoItem>> GetAllAsync() 
        {
            return await _context.TodoItems.AsNoTracking().ToListAsync();
        }
        public async Task<TodoItem?> GetAsync(long id)
        {
            return await _context.TodoItems.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        }
        public async Task AddAsync(TodoItem todoItem)
        {
            await _context.TodoItems.AddAsync(todoItem);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TodoItem todoItem)
        {
            var existing = await _context.TodoItems.FindAsync(todoItem.Id);
            if (existing == null)
                return;

            existing.Title = todoItem.Title;
            existing.IsComplete = todoItem.IsComplete;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(long id)
        {
            var itemToRemove = await _context.TodoItems.FindAsync(id);
            if (itemToRemove != null)
            {
                _context.TodoItems.Remove(itemToRemove);
                await _context.SaveChangesAsync();
            }
        }
    }
}