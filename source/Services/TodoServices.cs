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
            return await _context.TodoItems.AsNoTracking().OrderBy(t => t.Id).ToListAsync();
        }
        public async Task<TodoItem?> GetAsync(long id)
        {
            return await _context.TodoItems.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        }
        public async Task<TodoItem> AddAsync(TodoItem todoItem)
        {
            _context.TodoItems.Add(todoItem);
            await _context.SaveChangesAsync();
            return todoItem;
        }

        public async Task<bool> UpdateAsync(TodoItem todoItem)
        {
            var existing = await _context.TodoItems.FindAsync(todoItem.Id);
            if (existing is null) return false;

            existing.Title = todoItem.Title;
            existing.IsComplete = todoItem.IsComplete;
            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var existing = await _context.TodoItems.FindAsync(id);
            if (existing is null) return false;

            _context.TodoItems.Remove(existing);

            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }
    }
}