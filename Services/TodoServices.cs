using TodoAPI.Models;

namespace TodoAPI.Services
{
    public class TodoServices
    {
        private readonly List<TodoItem> todos;

        public TodoServices()
        {
            todos = new List<TodoItem>( new TodoItem[]
            {
                new TodoItem { Id = 1, Title = "Learn C#", IsComplete = false },
                new TodoItem { Id = 2, Title = "Build a web API", IsComplete = false },
                new TodoItem { Id = 3, Title = "Write unit tests", IsComplete = false }
            });
        }

        public IEnumerable<TodoItem> GetAll()
        {
            return todos;
        }

        public TodoItem? GetById(long id)
        {
            return todos.FirstOrDefault(item => item.Id == id);
        }

        public void Add(TodoItem todoItem)
        {
            todos.Add(todoItem);
        }

        public void Update(TodoItem todoItem)
        {
            var existingItem = GetById(todoItem.Id);
            if (existingItem != null)
            {
                existingItem.Title = todoItem.Title;
                existingItem.IsComplete = todoItem.IsComplete;
            }
        }

        public void Delete(long id)
        {
            var itemToRemove = GetById(id);
            if (itemToRemove != null)
            {
                todos.Remove(itemToRemove);
            }
        }
    }
}