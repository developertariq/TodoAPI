using TodoAPI.Models;
using TodoAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace TodoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly TodoServices _todoServices;

        public TodoController(TodoServices todoServices)
        {
            _todoServices = todoServices;
        }

        [HttpGet]
        public ActionResult<IEnumerable<TodoItem>> GetAll()
        {
            var todos = _todoServices.GetAll();
            return Ok(todos);
        }

        [HttpGet("{id}")]
        public ActionResult<TodoItem> Get(long id)
        {
            var todoItem = _todoServices.Get(id);
            if (todoItem == null)
            {
                return NotFound();
            }
            return Ok(todoItem);
        }

        [HttpPost]
        public ActionResult<TodoItem> Create(TodoItem todoItem)
        {
            if (string.IsNullOrWhiteSpace(todoItem.Title)){
                return BadRequest("Title cannot be empty or whitespace.");
            }
            _todoServices.Add(todoItem);
            return CreatedAtAction(nameof(Get), new { id = todoItem.Id }, todoItem);
        }

        [HttpPut("{id}")]
        public IActionResult Update(long id, TodoItem todoItem)
        {
            if (id != todoItem.Id)
            {
                return BadRequest();
            }
            if (string.IsNullOrWhiteSpace(todoItem.Title))
            {
                return BadRequest("Title cannot be empty or whitespace.");
            }
            var existingItem = _todoServices.Get(id);
            if (existingItem == null)
            {
                return NotFound();
            }

            _todoServices.Update(todoItem);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(long id)
        {
            var existingItem = _todoServices.Get(id);
            if (existingItem == null)
            {
                return NotFound();
            }

            _todoServices.Delete(id);
            return NoContent();
        }
    }
}