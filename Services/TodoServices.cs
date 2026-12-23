using TodoAPI.Models;

namespace TodoAPI.Services
{
    public class TodoServices
    {
        private readonly List<TodoItem> todos;

        public TodoServices()
        {
            todos = new List<TodoItem>
            {
                new TodoItem { Id = 1, Title = "Buy Groceries", IsComplete = false },
                new TodoItem { Id = 2, Title = "Veggie", IsComplete = false }
            };
        }

        public IEnumerable<TodoItem> GetAll()
        {
            return todos;
        }

        public TodoItem? Get(long id)
        {
            return todos.FirstOrDefault(item => item.Id == id);
        }

        public void Add(TodoItem todoItem)
        {
            todoItem.Id = todos.Count > 0 ? todos.Max(p => p.Id) + 1 : 1;
            todos.Add(todoItem);
        }

        public void Update(TodoItem todoItem)
        {
            var index = todos.FindIndex(p => p.Id == todoItem.Id);
            if(index == -1)
                return;

            todos[index] = todoItem;
        }

        public void Delete(long id)
        {
            var itemToRemove = Get(id);
            if (itemToRemove != null)
            {
                todos.Remove(itemToRemove);
            }
        }
    }
}