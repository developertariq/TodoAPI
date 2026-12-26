using TodoAPI.Models;
using TodoAPI.Services;
using Microsoft.AspNetCore.Mvc;
using TodoAPI.DTOs;
namespace TodoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly ITodoService _todoService;
        public TodoController(ITodoService todoService)
        {
            _todoService = todoService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TodoResponse>>> GetAll()
        {
            var todos = await _todoService.GetAllAsync();
            return Ok(todos.Select(t => t.ToResponse()));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TodoResponse>> Get(long id)
        {
            var todoItem = await _todoService.GetAsync(id);
            if (todoItem == null)
            {
                return NotFound();
            }
            return Ok(todoItem.ToResponse());
        }

        [HttpPost]
        public async Task<ActionResult<TodoResponse>> Create(CreateTodoRequest request)
        {
            var todoItem = new TodoItem { Title = request.Title, IsComplete = request.IsComplete };
            await _todoService.AddAsync(todoItem);
            return CreatedAtAction(nameof(Get), new { id = todoItem.Id }, todoItem.ToResponse());
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, UpdateTodoRequest request)
        {          
            var todoItem = new TodoItem
            {
                Id = id,
                Title = request.Title,
                IsComplete = request.IsComplete
            };
            return await _todoService.UpdateAsync(todoItem) ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            return await _todoService.DeleteAsync(id) ? NoContent() : NotFound();
        }
    }
}