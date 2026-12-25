using TodoAPI.Models;
using TodoAPI.Services;
using Microsoft.AspNetCore.Mvc;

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
        public async Task<ActionResult<IEnumerable<TodoItem>>> GetAll()
        {
            var todos = await _todoService.GetAllAsync();
            return Ok(todos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TodoItem>> Get(long id)
        {
            var todoItem = await _todoService.GetAsync(id);
            if (todoItem == null)
            {
                return NotFound();
            }
            return Ok(todoItem);
        }

        [HttpPost]
        public async Task<ActionResult<TodoItem>> Create(TodoItem todoItem)
        {
            if (string.IsNullOrWhiteSpace(todoItem.Title))
            {
                return BadRequest("Title cannot be empty or whitespace.");
            }
            await _todoService.AddAsync(todoItem);
            return CreatedAtAction(nameof(Get), new { id = todoItem.Id }, todoItem);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, TodoItem todoItem)
        {
            if (id != todoItem.Id)
            {
                return BadRequest();
            }
            if (string.IsNullOrWhiteSpace(todoItem.Title))
            {
                return BadRequest("Title cannot be empty or whitespace.");
            }
            var existingItem = await _todoService.GetAsync(id);
            if (existingItem == null)
            {
                return NotFound();
            }

            await _todoService.UpdateAsync(todoItem);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var existingItem = await _todoService.GetAsync(id);
            if (existingItem == null)
            {
                return NotFound();
            }

            await _todoService.DeleteAsync(id);
            return NoContent();
        }
    }
}